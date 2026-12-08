import { Minus, Plus } from 'lucide-react'

export type FaqItem = {
  question: string
  answer: string
}

export function FAQAccordion({ items }: { items: FaqItem[] }) {
  return (
    <div className="divide-y divide-border border-y border-border">
      {items.map((item) => (
        <details key={item.question} className="group py-5">
          <summary className="flex cursor-pointer list-none items-start justify-between gap-6 rounded-md text-left focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring/60">
            <span className="text-heading-md font-medium text-foreground">{item.question}</span>
            <span className="mt-0.5 flex size-7 shrink-0 items-center justify-center rounded-full border border-border bg-background text-muted-foreground transition-colors group-open:bg-muted">
              <Plus className="size-4 group-open:hidden" aria-hidden />
              <Minus className="hidden size-4 group-open:block" aria-hidden />
            </span>
          </summary>
          <p className="mt-3 max-w-3xl text-body-md leading-7 text-muted-foreground">{item.answer}</p>
        </details>
      ))}
    </div>
  )
}
