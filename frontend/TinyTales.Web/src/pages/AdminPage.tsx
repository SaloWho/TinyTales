import { FormEvent, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';
import { PageHeader } from '../components/PageHeader';
import { CreateStoryInput, useContent } from '../content/ContentContext';

export function AdminPage() {
  const { logout, userName } = useAuth();
  const { addStory, stories } = useContent();
  const [status, setStatus] = useState('');
  const [form, setForm] = useState<CreateStoryInput>({
    title: '',
    description: '',
    content: '',
    coverImageUrl: 'https://images.unsplash.com/photo-1503454537195-1dcabb73ffb9?auto=format&fit=crop&w=900&q=80',
    illustrationUrl: 'https://images.unsplash.com/photo-1503919545889-aef636e10ad4?auto=format&fit=crop&w=900&q=80',
    caption: '',
    readingLevel: 'Beginner',
    ageRange: '4-7',
    minutes: 4,
    tags: [],
  });

  function updateField<TKey extends keyof CreateStoryInput>(key: TKey, value: CreateStoryInput[TKey]) {
    setForm((current) => ({ ...current, [key]: value }));
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!form.title.trim() || !form.description.trim() || !form.content.trim()) {
      setStatus('Title, description, and story text are required.');
      return;
    }

    const story = addStory({
      ...form,
      tags: form.tags.map((tag) => tag.trim()).filter(Boolean),
    });

    setStatus(`Story saved: ${story.title}`);
    setForm((current) => ({
      ...current,
      title: '',
      description: '',
      content: '',
      caption: '',
      tags: [],
    }));
  }

  return (
    <>
      <PageHeader
        eyebrow="Admin"
        title="Content desk"
        description={`Signed in as ${userName}. Add stories now; games and learning content management can come next.`}
      />
      <div className="adminActions">
        <button className="secondaryButton" type="button" onClick={logout}>Logout</button>
      </div>

      <section className="adminWorkspace">
        <form className="adminForm" onSubmit={handleSubmit}>
          <h2>Add a story</h2>
          <label>
            Title
            <input
              value={form.title}
              onChange={(event) => updateField('title', event.target.value)}
              placeholder="The Rainbow Door"
            />
          </label>
          <label>
            Short description
            <textarea
              value={form.description}
              onChange={(event) => updateField('description', event.target.value)}
              placeholder="A gentle story about colors and courage."
              rows={3}
            />
          </label>
          <label>
            Story text
            <textarea
              value={form.content}
              onChange={(event) => updateField('content', event.target.value)}
              placeholder="Write the first page of the story..."
              rows={6}
            />
          </label>
          <div className="formGrid">
            <label>
              Age range
              <input
                value={form.ageRange}
                onChange={(event) => updateField('ageRange', event.target.value)}
                placeholder="4-7"
              />
            </label>
            <label>
              Reading level
              <input
                value={form.readingLevel}
                onChange={(event) => updateField('readingLevel', event.target.value)}
                placeholder="Beginner"
              />
            </label>
            <label>
              Minutes
              <input
                min={1}
                type="number"
                value={form.minutes}
                onChange={(event) => updateField('minutes', Number(event.target.value))}
              />
            </label>
          </div>
          <label>
            Cover image URL
            <input
              value={form.coverImageUrl}
              onChange={(event) => updateField('coverImageUrl', event.target.value)}
            />
          </label>
          <label>
            Illustration URL
            <input
              value={form.illustrationUrl}
              onChange={(event) => updateField('illustrationUrl', event.target.value)}
            />
          </label>
          <label>
            Illustration caption
            <input
              value={form.caption}
              onChange={(event) => updateField('caption', event.target.value)}
              placeholder="A bright door waits under the tree."
            />
          </label>
          <label>
            Tags
            <input
              value={form.tags.join(', ')}
              onChange={(event) => updateField('tags', event.target.value.split(','))}
              placeholder="colors, courage, friendship"
            />
          </label>
          {status ? <p className="formStatus">{status}</p> : null}
          <button className="primaryButton" type="submit">Save story</button>
        </form>

        <aside className="adminList">
          <h2>Stories</h2>
          {stories.map((story) => (
            <Link key={story.slug} to={`/stories/${story.slug}`}>
              <strong>{story.title}</strong>
              <span>{story.ageRange} years · {story.minutes} min</span>
            </Link>
          ))}
        </aside>
      </section>

      <section className="adminGrid">
        <article>
          <strong>Stories</strong>
          <span>Story creation is available with browser storage.</span>
        </article>
        <article>
          <strong>Games</strong>
          <span>Types, difficulty, publishing later.</span>
        </article>
        <article>
          <strong>Learning</strong>
          <span>Activities and exercises later.</span>
        </article>
      </section>
    </>
  );
}
