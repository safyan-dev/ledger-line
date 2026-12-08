import { Check } from 'lucide-react'
import { Link } from 'react-router-dom'
import { ProductShot } from '@/public-site/components/product-shot'
import { useCases } from '@/public-site/content'
import { Tabs, TabsContent, TabsList, TabsTrigger } from '@/components/ui/tabs'

const shots = {
  finance: {
    kind: 'reconciliation' as const,
    alt: 'Ledgerline reconciliation results showing expected and actual amounts, outcomes and matching rules.',
  },
  operations: {
    kind: 'payments' as const,
    alt: 'Ledgerline payments table showing provider transactions, order links, amounts and current status.',
  },
  reconciliation: {
    kind: 'dashboard' as const,
    alt: 'Ledgerline reconciliation dashboard showing matched coverage, exceptions and the review queue.',
  },
}

export function RoleTabs() {
  return (
    <Tabs defaultValue={useCases[0].id} className="gap-8">
      <TabsList variant="line" className="mx-auto flex w-full max-w-2xl justify-center overflow-x-auto">
        {useCases.map((useCase) => {
          const Icon = useCase.icon
          return (
            <TabsTrigger key={useCase.id} value={useCase.id} className="min-w-fit px-4 text-body-md">
              <Icon className="size-4" aria-hidden />
              {useCase.role}
            </TabsTrigger>
          )
        })}
      </TabsList>

      {useCases.map((useCase) => {
        const shot = shots[useCase.id as keyof typeof shots]
        if (!shot) return null

        return (
          <TabsContent key={useCase.id} value={useCase.id} className="mt-6">
            <div className="grid gap-10 lg:grid-cols-[minmax(0,0.82fr)_minmax(0,1.18fr)] lg:items-center lg:gap-16">
              <div>
                <p className="text-micro-cap uppercase text-muted-foreground">{useCase.role}</p>
                <h3 className="mt-3 font-display text-display-md text-foreground sm:text-display-lg">
                  {useCase.title}
                </h3>
                <p className="mt-4 text-body-lg leading-7 text-muted-foreground">{useCase.description}</p>
                <p className="mt-4 text-body-md leading-7 text-muted-foreground">{useCase.detail}</p>
                <ul className="mt-6 space-y-2.5">
                  {useCase.outcomes.map((outcome) => (
                    <li key={outcome} className="flex gap-3 text-body-md leading-6 text-foreground">
                      <Check className="mt-1 size-4 shrink-0 text-success" aria-hidden />
                      {outcome}
                    </li>
                  ))}
                </ul>
                <Link
                  to="/use-cases"
                  className="mt-7 inline-flex text-body-md font-medium text-link underline-offset-4 hover:underline"
                >
                  Explore this use case
                </Link>
              </div>
              <div className="min-w-0">
                <ProductShot shot={shot.kind} alt={shot.alt} />
              </div>
            </div>
          </TabsContent>
        )
      })}
    </Tabs>
  )
}
