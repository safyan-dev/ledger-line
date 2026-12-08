import { LegalPage } from '@/public-site/pages/legal-page'

const sections = [
  {
    title: 'Using the service',
    paragraphs: [
      'Ledgerline is a payment operations workspace. It records orders and provider payment events, reconciles transactions and presents exceptions for review.',
      'You are responsible for the accuracy of the records you enter and for using the workspace only for lawful business purposes.',
    ],
  },
  {
    title: 'Accounts and workspaces',
    paragraphs: [
      'Access is scoped to a workspace and the role assigned to each member. Workspace administrators are responsible for inviting, removing and reviewing members.',
      'Keep credentials private. A final agreement should describe account security obligations, suspension and termination in more detail.',
    ],
  },
  {
    title: 'Payments and providers',
    paragraphs: [
      'Ledgerline does not process card payments, hold funds or move money. Provider integrations in this build are simulated.',
      'A payment provider is responsible for its own service. Ledgerline reconciles the events it receives and does not guarantee a provider’s availability or settlement behavior.',
    ],
  },
  {
    title: 'Acceptable use',
    paragraphs: [
      'Do not attempt to access another workspace, bypass role controls, disrupt the service or use it to store data you do not have permission to handle.',
      'Do not rely on placeholder legal copy as a final statement of rights or obligations.',
    ],
  },
  {
    title: 'Availability and changes',
    paragraphs: [
      'The service may change as the product develops. Features, limits and integrations may be added, changed or removed.',
      'This build is provided for evaluation and development. A final agreement should define availability commitments, support levels and liability.',
    ],
  },
  {
    title: 'Contact',
    paragraphs: [
      'Questions about these terms can go to the team through the contact page.',
      'This page is placeholder copy and should be replaced with reviewed terms before launch.',
    ],
  },
]

export function TermsPage() {
  return (
    <LegalPage
      page="terms"
      eyebrow="Legal"
      title="Terms of Service"
      updated="December 2026"
      sections={sections}
    />
  )
}
