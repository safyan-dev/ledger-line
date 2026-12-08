import { LegalPage } from '@/public-site/pages/legal-page'

const sections = [
  {
    title: 'Information we handle',
    paragraphs: [
      'Ledgerline handles account details, workspace membership information, order records and payment event records that a workspace chooses to store. The public website may also receive basic technical information when a page is requested.',
      'Provider integrations in this build are simulated. Ledgerline does not connect to a live payment provider account or process real card data here.',
    ],
  },
  {
    title: 'How information is used',
    paragraphs: [
      'Workspace data is used to provide the reconciliation product: recording orders and payments, processing provider events, producing reconciliation results and presenting exceptions for review.',
      'Account information is used to authenticate users, manage workspace access and provide support.',
    ],
  },
  {
    title: 'Provider events and audit history',
    paragraphs: [
      'Provider event payloads are stored so a payment can be traced back to the event that created or changed it. Business actions such as manual matches and refunds are recorded with an actor, timestamp and reason.',
      'This history exists to make reconciliation reviewable. Access should be limited to the workspace members who need it.',
    ],
  },
  {
    title: 'Sharing and retention',
    paragraphs: [
      'This build does not sell workspace data. Data is shared only as needed to operate the product, comply with an obligation or protect the service.',
      'Retention depends on the workspace plan and configuration. A final policy should describe the specific retention periods that apply to each record type.',
    ],
  },
  {
    title: 'Security',
    paragraphs: [
      'Access to workspace data is scoped to the authenticated user and workspace. Sensitive actions are role-controlled and recorded in the audit history.',
      'No system is perfectly secure. A final policy should describe the security program, incident response commitments and any certifications that actually apply.',
    ],
  },
  {
    title: 'Your choices and contact',
    paragraphs: [
      'Workspace administrators can manage members and settings. Questions about access, correction or deletion should go to the workspace administrator first.',
      'For privacy questions about this placeholder page, contact the team through the contact page. This copy should be replaced with a reviewed policy before launch.',
    ],
  },
]

export function PrivacyPage() {
  return (
    <LegalPage
      page="privacy"
      eyebrow="Legal"
      title="Privacy Policy"
      updated="December 2026"
      sections={sections}
    />
  )
}
