export type Story = {
  slug: string;
  title: string;
  description: string;
  coverImageUrl: string;
  readingLevel: string;
  ageRange: string;
  minutes: number;
  tags: string[];
  pages: StoryPage[];
};

export type StoryPage = {
  text: string;
  illustrationUrl: string;
  caption: string;
};

export type LearningActivity = {
  slug: string;
  title: string;
  activityType: string;
  difficulty: string;
  ageRange: string;
  prompt: string;
};

export const stories: Story[] = [
  {
    slug: 'luna-and-the-moon-kites',
    title: 'Luna and the Moon Kites',
    description: 'Luna learns how patience helps tiny ideas fly high.',
    coverImageUrl: 'https://images.unsplash.com/photo-1503454537195-1dcabb73ffb9?auto=format&fit=crop&w=900&q=80',
    readingLevel: 'Early Reader',
    ageRange: '4-7',
    minutes: 5,
    tags: ['friendship', 'patience', 'night sky'],
    pages: [
      {
        text: 'Luna found a little paper kite under her bed. It shimmered like moonlight and waited quietly in her hands.',
        illustrationUrl: 'https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=80',
        caption: 'Luna discovers a silvery kite.',
      },
      {
        text: 'She ran outside, but the kite would not fly. Luna took a slow breath, tied one careful knot, and tried again.',
        illustrationUrl: 'https://images.unsplash.com/photo-1530841344095-7ed0a59f808c?auto=format&fit=crop&w=900&q=80',
        caption: 'A patient knot makes the kite ready.',
      },
      {
        text: 'This time the kite lifted gently, carrying Luna’s wish all the way to the moon.',
        illustrationUrl: 'https://images.unsplash.com/photo-1444703686981-a3abbc4d4fe3?auto=format&fit=crop&w=900&q=80',
        caption: 'The kite rises into the bright night.',
      },
    ],
  },
  {
    slug: 'milo-counts-the-raindrops',
    title: 'Milo Counts the Raindrops',
    description: 'A rainy-day counting story about noticing small wonders.',
    coverImageUrl: 'https://images.unsplash.com/photo-1519692933481-e162a57d6721?auto=format&fit=crop&w=900&q=80',
    readingLevel: 'Beginner',
    ageRange: '3-6',
    minutes: 4,
    tags: ['numbers', 'weather', 'curiosity'],
    pages: [
      {
        text: 'Milo watched one raindrop slide down the window. Then another. Then three more raced beside it.',
        illustrationUrl: 'https://images.unsplash.com/photo-1515694346937-94d85e41e6f0?auto=format&fit=crop&w=900&q=80',
        caption: 'Raindrops make tiny racing trails.',
      },
      {
        text: 'He counted puddles, umbrellas, and boots until the whole street felt like a number song.',
        illustrationUrl: 'https://images.unsplash.com/photo-1499346030926-9a72daac6c63?auto=format&fit=crop&w=900&q=80',
        caption: 'A rainy street full of things to count.',
      },
    ],
  },
  {
    slug: 'the-shape-parade',
    title: 'The Shape Parade',
    description: 'Circles, squares, and triangles march through a bright town.',
    coverImageUrl: 'https://images.unsplash.com/photo-1558618666-fcd25c85cd64?auto=format&fit=crop&w=900&q=80',
    readingLevel: 'Picture Story',
    ageRange: '3-5',
    minutes: 3,
    tags: ['shapes', 'colors', 'play'],
    pages: [
      {
        text: 'The circles rolled first. The squares stepped second. The triangles twirled at the end.',
        illustrationUrl: 'https://images.unsplash.com/photo-1509228627152-72ae9ae6848d?auto=format&fit=crop&w=900&q=80',
        caption: 'Shapes gather for a cheerful parade.',
      },
    ],
  },
];

export const learningActivities: LearningActivity[] = [
  {
    slug: 'addition-1-to-10',
    title: 'Addition from 1 to 10',
    activityType: 'Addition',
    difficulty: 'Easy',
    ageRange: '5-7',
    prompt: 'Add two friendly numbers and choose the answer.',
  },
  {
    slug: 'subtraction-1-to-10',
    title: 'Subtraction from 1 to 10',
    activityType: 'Subtraction',
    difficulty: 'Easy',
    ageRange: '5-7',
    prompt: 'Take away small numbers without going below zero.',
  },
  {
    slug: 'count-objects',
    title: 'Count Objects',
    activityType: 'Counting',
    difficulty: 'Easy',
    ageRange: '3-6',
    prompt: 'Count colorful groups and tap the matching number.',
  },
  {
    slug: 'match-number-to-quantity',
    title: 'Match Number to Quantity',
    activityType: 'Matching',
    difficulty: 'Easy',
    ageRange: '4-6',
    prompt: 'Pair a number with the group that shows the same amount.',
  },
  {
    slug: 'compare-numbers',
    title: 'Compare Numbers',
    activityType: 'Compare',
    difficulty: 'Medium',
    ageRange: '6-8',
    prompt: 'Find which number is bigger, smaller, or equal.',
  },
];

export const gameCards = [
  {
    title: 'Paint Studio',
    path: '/games/paint',
    description: 'Draw with bright brushes on a clean canvas.',
    accent: 'coral',
  },
  {
    title: 'Shape Match',
    path: '/games/shapes',
    description: 'Match shapes to their friendly homes.',
    accent: 'teal',
  },
  {
    title: 'Math Pop',
    path: '/games/math',
    description: 'Solve quick addition and subtraction questions.',
    accent: 'gold',
  },
];
