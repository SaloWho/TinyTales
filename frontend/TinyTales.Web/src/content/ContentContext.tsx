import { createContext, ReactNode, useContext, useMemo, useState } from 'react';
import { Story, stories as seedStories } from '../data/mockData';

export type CreateStoryInput = {
  title: string;
  description: string;
  content: string;
  coverImageUrl: string;
  illustrationUrl: string;
  caption: string;
  readingLevel: string;
  ageRange: string;
  minutes: number;
  tags: string[];
};

type ContentContextValue = {
  stories: Story[];
  addStory: (input: CreateStoryInput) => Story;
};

const ContentContext = createContext<ContentContextValue | null>(null);
const storageKey = 'tinytales.stories';

function createSlug(value: string, existingSlugs: string[]) {
  const baseSlug = value
    .trim()
    .toLowerCase()
    .replace(/[^a-z0-9\s-]/g, '')
    .replace(/\s+/g, '-')
    .replace(/-+/g, '-')
    .replace(/^-|-$/g, '') || 'story';

  let slug = baseSlug;
  let index = 2;

  while (existingSlugs.includes(slug)) {
    slug = `${baseSlug}-${index}`;
    index += 1;
  }

  return slug;
}

function loadStories() {
  const stored = localStorage.getItem(storageKey);

  if (!stored) {
    return seedStories;
  }

  try {
    const customStories = JSON.parse(stored) as Story[];
    return [...customStories, ...seedStories];
  } catch {
    localStorage.removeItem(storageKey);
    return seedStories;
  }
}

export function ContentProvider({ children }: { children: ReactNode }) {
  const [stories, setStories] = useState<Story[]>(loadStories);

  const value = useMemo<ContentContextValue>(() => ({
    stories,
    addStory: (input: CreateStoryInput) => {
      const story: Story = {
        slug: createSlug(input.title, stories.map((item) => item.slug)),
        title: input.title.trim(),
        description: input.description.trim(),
        coverImageUrl: input.coverImageUrl.trim(),
        readingLevel: input.readingLevel.trim(),
        ageRange: input.ageRange.trim(),
        minutes: input.minutes,
        tags: input.tags,
        pages: [
          {
            text: input.content.trim(),
            illustrationUrl: input.illustrationUrl.trim(),
            caption: input.caption.trim(),
          },
        ],
      };

      const stored = localStorage.getItem(storageKey);
      const customStories = stored ? JSON.parse(stored) as Story[] : [];
      const nextCustomStories = [story, ...customStories];
      localStorage.setItem(storageKey, JSON.stringify(nextCustomStories));
      setStories([story, ...stories]);

      return story;
    },
  }), [stories]);

  return (
    <ContentContext.Provider value={value}>
      {children}
    </ContentContext.Provider>
  );
}

export function useContent() {
  const context = useContext(ContentContext);

  if (!context) {
    throw new Error('useContent must be used inside ContentProvider.');
  }

  return context;
}
