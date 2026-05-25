import { Link } from 'react-router-dom';
import { PageHeader } from '../components/PageHeader';
import { learningActivities } from '../data/mockData';

export function LearningPage() {
  return (
    <>
      <PageHeader
        eyebrow="Learning"
        title="Simple activities"
        description="Practice numbers, counting, matching, and comparing."
      />

      <section className="activityList">
        {learningActivities.map((activity) => (
          <article className="activityRow" key={activity.slug}>
            <div>
              <p className="metadata">{activity.activityType} - {activity.difficulty} - {activity.ageRange} years</p>
              <h2>{activity.title}</h2>
              <p>{activity.prompt}</p>
            </div>
            <Link className="primaryButton" to={`/learning/${activity.slug}`}>Start</Link>
          </article>
        ))}
      </section>
    </>
  );
}
