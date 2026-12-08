import type { Problem } from '@/public-site/content'

export function ProofList({
  eyebrow,
  title,
  description,
  items,
}: {
  eyebrow: string
  title: string
  description: string
  items: Problem[]
}) {
  return (
    <div className="grid gap-10 lg:grid-cols-[minmax(0,0.8fr)_minmax(0,1.2fr)] lg:gap-20">
      <div className="lg:self-start">
        <p className="flex items-center gap-2 text-caption font-medium text-muted-foreground">
          <span className="h-px w-5 bg-primary" aria-hidden />
          {eyebrow}
        </p>
        <h2 className="mt-4 max-w-md font-display text-display-lg text-foreground sm:text-display-xl">
          {title}
        </h2>
        <p className="mt-4 max-w-md text-body-lg leading-7 text-muted-foreground">{description}</p>
      </div>

      <ol className="divide-y divide-border border-y border-border/80">
        {items.map((problem, index) => (
          <li key={problem.title} className="grid grid-cols-[auto_minmax(0,1fr)] gap-5 py-6 sm:gap-8">
            <span className="font-display text-display-md leading-none tabular-nums text-primary/70">
              {String(index + 1).padStart(2, '0')}
            </span>
            <div>
              <h3 className="font-sans text-heading-md text-foreground">{problem.title}</h3>
              <p className="mt-2 text-body-md leading-6 text-muted-foreground">{problem.description}</p>
            </div>
          </li>
        ))}
      </ol>
    </div>
  )
}
