import {
  BadgeCheck,
  CircleAlert,
  Copy,
  CreditCard,
  FileSpreadsheet,
  GitCompareArrows,
  Layers,
  LineChart,
  ScrollText,
  ShieldCheck,
  ShoppingCart,
  Users,
  Webhook,
  type LucideIcon,
} from 'lucide-react'

export type Problem = {
  title: string
  description: string
}

export type Capability = {
  key: string
  title: string
  problem: string
  solution: string
  value: string
  icon: LucideIcon
}

export type Step = {
  title: string
  description: string
}

export type UseCase = {
  id: string
  role: string
  title: string
  description: string
  detail: string
  outcomes: string[]
  icon: LucideIcon
}

export type FaqItem = {
  question: string
  answer: string
}

export type ProductView = {
  key: string
  title: string
  description: string
}

export type ValuePoint = {
  title: string
  description: string
}

export const problems: Problem[] = [
  {
    title: 'Payments arrive in fragments',
    description:
      'Every provider names the same transaction differently, so finance teams cannot tell which payment belongs to which order.',
  },
  {
    title: 'Duplicates quietly inflate the books',
    description:
      'Webhooks are retried by design. Without deduplication, one payment can look like two and revenue is overstated.',
  },
  {
    title: 'Reconciliation happens too late',
    description:
      'Spreadsheet matching runs weekly or monthly. By the time a gap is found, the customer and the order are already cold.',
  },
  {
    title: 'Nobody can prove what changed',
    description:
      'Manual adjustments leave no consistent trail, so audits and month-end reviews turn into archaeology.',
  },
]

export const valuePoints: ValuePoint[] = [
  {
    title: 'One authoritative payment record',
    description: 'Every provider transaction is stored once, with the identifiers needed to trace it back.',
  },
  {
    title: 'Every match can be explained',
    description: 'Each result records the strategy, candidate and reason that produced it.',
  },
  {
    title: 'Exceptions surface first',
    description: 'Unmatched, mismatched and ambiguous payments are grouped into a review queue, not buried in a list.',
  },
  {
    title: 'Decisions stay auditable',
    description: 'Manual matches, refunds and settings changes leave an audit trail behind them.',
  },
]

export const capabilities: Capability[] = [
  {
    key: 'payment-tracking',
    title: 'Payment transaction visibility',
    problem: 'Payments are scattered across provider dashboards with no shared view.',
    solution: 'Every transaction is recorded once with its provider identifiers, amount, currency and status.',
    value: 'Finance sees one authoritative list instead of logging into four providers.',
    icon: CreditCard,
  },
  {
    key: 'order-management',
    title: 'Order and payment tracking',
    problem: 'Orders live in one system and money lands in another, with no reliable link between them.',
    solution: 'Orders track expected, paid and remaining amounts, and every allocation is recorded.',
    value: 'Operators know exactly how much is still owed on each order.',
    icon: ShoppingCart,
  },
  {
    key: 'webhook-processing',
    title: 'Webhook event processing',
    problem: 'Provider events are the source of truth but arrive as noisy payloads.',
    solution: 'Signed events are verified, stored raw and processed into payment state with a correlation trail.',
    value: 'Payment status updates itself, without a human copying values across systems.',
    icon: Webhook,
  },
  {
    key: 'reconciliation',
    title: 'Payment reconciliation',
    problem: 'Matching is manual, inconsistent and impossible to explain after the fact.',
    solution: 'A deterministic engine matches on order, reference, customer, amount and date, then records the strategy it used.',
    value: 'Every match can be explained, reviewed and repeated.',
    icon: GitCompareArrows,
  },
  {
    key: 'exceptions',
    title: 'Exception and discrepancy identification',
    problem: 'Exceptions are buried among successful payments until someone goes looking.',
    solution: 'Results are classified as matched, mismatched, overpaid, ambiguous or unmatched, and surfaced as a review queue.',
    value: 'The team works the exceptions first instead of scanning everything.',
    icon: CircleAlert,
  },
  {
    key: 'duplicate-handling',
    title: 'Duplicate event handling',
    problem: 'Retried deliveries create the same payment twice and distort totals.',
    solution: 'Event identity and payload hashes are enforced, so a replay is counted as a duplicate, not a new payment.',
    value: 'Numbers stay accurate even when a provider retries aggressively.',
    icon: Copy,
  },
  {
    key: 'audit-history',
    title: 'Audit history',
    problem: 'Manual fixes are untraceable, so nobody can answer who changed what.',
    solution: 'Every business action writes an audit row with actor, module, entity and correlation id.',
    value: 'Month-end and external audits are a lookup, not an investigation.',
    icon: ScrollText,
  },
  {
    key: 'reporting',
    title: 'Financial visibility and reporting',
    problem: 'Leadership sees totals without knowing how much is still unresolved.',
    solution: 'The dashboard reports matched coverage, unmatched value and payments awaiting a decision.',
    value: 'Decisions are made from current payment state, not last week’s export.',
    icon: LineChart,
  },
  {
    key: 'collaboration',
    title: 'Team collaboration',
    problem: 'One person owns the spreadsheet, and the rest of the team is blind.',
    solution: 'Shared roles, a common review queue and recorded manual matches keep the team working from one record.',
    value: 'Work is shared without losing accountability.',
    icon: Users,
  },
]

export const steps: Step[] = [
  {
    title: 'Orders enter the system',
    description: 'An order records what the customer should pay, in which currency, and how to recognise it later.',
  },
  {
    title: 'Provider payment events are received',
    description: 'Signed webhook events are accepted and stored with the provider, event id and payload.',
  },
  {
    title: 'Payment information is processed',
    description: 'Events are normalised, duplicates are rejected, and the payment moves through its lifecycle.',
  },
  {
    title: 'Transactions are matched against orders',
    description: 'The engine tries order id, reference, customer and amount, then amount and date.',
  },
  {
    title: 'Results are classified',
    description: 'Each payment becomes matched, partially matched, mismatched, overpaid, ambiguous, awaiting cut-off or unmatched.',
  },
  {
    title: 'Finance reviews the exceptions',
    description: 'The team works the review queue, resolves breaks and every decision lands in the audit trail.',
  },
]

export const capabilityHighlights = [
  { icon: BadgeCheck, label: 'Deterministic matching' },
  { icon: Layers, label: 'One record per payment' },
  { icon: ScrollText, label: 'Auditable decisions' },
]

export const keyCapabilities = [
  {
    title: 'Idempotent webhook ingestion',
    description: 'Each provider event is stored once and accepted quickly, so retries cannot double-count a payment.',
    icon: Webhook,
  },
  {
    title: 'Duplicate protection',
    description: 'Event identity and payload hashes reject replayed deliveries before they reach the ledger.',
    icon: Copy,
  },
  {
    title: 'Configurable matching cascade',
    description: 'Enable the strategies that fit your operation and see which rule produced every match.',
    icon: GitCompareArrows,
  },
  {
    title: 'Exception review queue',
    description: 'Work unmatched, mismatched, overpaid and ambiguous payments from one aged queue.',
    icon: CircleAlert,
  },
  {
    title: 'Manual match and refund controls',
    description: 'Resolve a break with a recorded manual match or refund, with the actor and reason preserved.',
    icon: BadgeCheck,
  },
  {
    title: 'Audit, roles and CSV export',
    description: 'Restrict sensitive actions by role, export payment records and keep a reviewable action history.',
    icon: FileSpreadsheet,
  },
]

export const useCases: UseCase[] = [
  {
    id: 'finance',
    role: 'Finance',
    title: 'Close the month without chasing spreadsheets',
    description:
      'Finance needs to know which orders are paid, which are partially paid, and which payments have no order.',
    detail:
      'Ledgerline keeps the expected amount on the order, the actual amount on the payment, and the difference on the reconciliation record. Month-end review starts from exceptions instead of a full transaction export.',
    outcomes: ['Matched coverage and open value in one dashboard', 'Every adjustment tied to an audit entry', 'CSV export for downstream finance tools'],
    icon: LineChart,
  },
  {
    id: 'operations',
    role: 'Operations',
    title: 'See payment status before a customer asks',
    description:
      'Operations monitors failed, delayed and awaiting payments so the team can act before an order stalls.',
    detail:
      'Payment state updates as signed provider events arrive. Failed and pending payments stay visible, and a payment that arrives before its order is held for a cut-off recheck instead of being written off.',
    outcomes: ['Current payment state, not a nightly export', 'Failed and awaiting payments surfaced together', 'A clear queue for follow-up'],
    icon: ShoppingCart,
  },
  {
    id: 'reconciliation',
    role: 'Reconciliation',
    title: 'Work every break from one review queue',
    description:
      'Analysts need to understand why a payment did not match, then resolve it without losing the trail.',
    detail:
      'Each reconciliation record carries the outcome, the strategy used and the reason. Analysts can filter by outcome, inspect the payment and order, and record a manual match when the automatic rules cannot decide.',
    outcomes: ['Outcome and reason recorded per payment', 'Manual matches with actor and timestamp', 'Reconciliation history that survives review'],
    icon: GitCompareArrows,
  },
]

export const faqs: FaqItem[] = [
  {
    question: 'What does Ledgerline do?',
    answer:
      'Ledgerline is a payment operations workspace. It records orders and provider payment events, reconciles transactions against orders, and gives finance and operations teams a review queue for unmatched or mismatched payments.',
  },
  {
    question: 'How does payment reconciliation work?',
    answer:
      'A deterministic matching engine compares each payment with candidate orders. It tries order id, exact reference, customer and amount, then amount and date. Every result records the strategy and reason that produced it.',
  },
  {
    question: 'Which payment providers are supported?',
    answer:
      'The current implementation uses simulated provider integrations: a mock provider and a Stripe-shaped adapter. Ledgerline does not connect to a live payment provider account or move money in this build.',
  },
  {
    question: 'How are unmatched or mismatched payments handled?',
    answer:
      'Definitive breaks such as amount mismatches, overpayments and ambiguous candidates go to the review queue. A payment with no candidate order can be deferred for a cut-off recheck. The team can review the record, inspect the linked order and record a manual match when appropriate.',
  },
  {
    question: 'Does Ledgerline process actual payments?',
    answer:
      'No. Ledgerline records and reconciles payment events. It does not process card payments, hold funds or move money. Provider integrations in this build are simulated.',
  },
  {
    question: 'How does a business get started?',
    answer:
      'Create a workspace from Start free, choose a plan and record your first orders and payments. You can change plans later in workspace settings.',
  },
]

export const productViews: ProductView[] = [
  {
    key: 'dashboard',
    title: 'Reconciliation dashboard',
    description: 'See matched coverage, unmatched value and the exceptions that need a decision.',
  },
  {
    key: 'payments',
    title: 'Payments table',
    description: 'Review every payment with its provider reference, amount, currency and current status.',
  },
  {
    key: 'reconciliation',
    title: 'Reconciliation results',
    description: 'Compare expected and actual amounts, filter by outcome and inspect the matching reason.',
  },
  {
    key: 'review',
    title: 'Discrepancy review',
    description: 'Open a break, inspect the linked order and payment, then record a manual match when needed.',
  },
]

export const aboutPrinciples = [
  {
    title: 'Correctness before speed',
    description: 'A payment that really arrived must never be lost because a downstream match failed.',
    icon: ShieldCheck,
  },
  {
    title: 'Explainable by default',
    description: 'Matching strategies, outcomes and manual decisions are recorded with their reason.',
    icon: ScrollText,
  },
  {
    title: 'One shared record',
    description: 'Finance, operations and analysts work from the same order, payment and reconciliation history.',
    icon: Users,
  },
]

export const contactChannels = [
  {
    title: 'Product questions',
    description: 'Ask about reconciliation workflows, supported provider shapes or plan limits.',
    value: 'hello@ledgerline.local',
  },
  {
    title: 'Workspace support',
    description: 'Existing customers can reach support from inside their workspace.',
    value: 'Support is available after sign-in',
  },
  {
    title: 'Security',
    description: 'Report a suspected vulnerability or a data-handling concern.',
    value: 'security@ledgerline.local',
  },
]

export type ProductModule = {
  index: string
  eyebrow: string
  title: string
  description: string
  points: string[]
  shot: 'dashboard' | 'payments' | 'reconciliation'
  shotAlt: string
}

export const productModules: ProductModule[] = [
  {
    index: '01',
    eyebrow: 'Capture',
    title: 'Every provider event becomes one payment record.',
    description:
      'Signed events are verified, stored raw and processed into a single transaction. A retried delivery is counted as a duplicate, not a second payment.',
    points: [
      'Idempotent webhook ingestion',
      'Duplicate protection by event identity and payload',
      'Provider identifiers kept on the record',
    ],
    shot: 'payments',
    shotAlt:
      'Ledgerline payments table showing provider transactions, linked orders, amounts and reconciliation status.',
  },
  {
    index: '02',
    eyebrow: 'Reconcile',
    title: 'Match on evidence, not guesswork.',
    description:
      'The matching cascade compares each payment with candidate orders, then records the strategy and reason behind the outcome so anyone can review it later.',
    points: [
      'Configurable matching cascade',
      'Expected, actual and difference on every record',
      'Matched, mismatched, overpaid and ambiguous outcomes',
    ],
    shot: 'reconciliation',
    shotAlt:
      'Ledgerline reconciliation table comparing expected and actual amounts, outcomes and matching rules.',
  },
  {
    index: '03',
    eyebrow: 'Review',
    title: 'Give every exception a decision.',
    description:
      'Unmatched and mismatched payments land in one queue ordered by age and SLA exposure. Resolving a break records the actor, timestamp and reason.',
    points: [
      'One review queue for open exceptions',
      'Manual match and refund controls',
      'Audit history that survives month-end',
    ],
    shot: 'dashboard',
    shotAlt:
      'Ledgerline reconciliation dashboard showing matched coverage, exception totals and the review queue.',
  },
]
