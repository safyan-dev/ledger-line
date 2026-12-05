import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState } from '@/components/data/empty-state'
import { formatPercent, formatShortDate } from '@/lib/format'
import type { OpsDailyPoint } from '@/types/api'

export function StpTrendChart({ points }: { points: OpsDailyPoint[] }) {
  const hasData = points.some((point) => point.autoMatched > 0 || point.manualMatches > 0 || point.breaks > 0)

  return (
    <Card className="border-border/80 shadow-[0_1px_2px_rgba(15,23,42,0.04)]">
      <CardHeader className="flex-row items-start justify-between space-y-0 pb-2">
        <div>
          <CardTitle className="text-base">Straight-through processing</CardTitle>
          <CardDescription>
            Share of resolved payments matched automatically, over the last 14 days.
          </CardDescription>
        </div>
        <div className="flex shrink-0 flex-wrap items-center gap-3 text-[11px] text-muted-foreground">
          <span className="flex items-center gap-1.5">
            <span className="size-2 rounded-full bg-success" aria-hidden /> STP rate
          </span>
          <span className="flex items-center gap-1.5">
            <span className="size-2 rounded-full bg-warning" aria-hidden /> Breaks
          </span>
        </div>
      </CardHeader>
      <CardContent className="pt-2">
        {hasData ? (
          <div className="h-[240px] w-full">
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={points} margin={{ top: 8, right: 8, bottom: 0, left: 0 }}>
                <CartesianGrid vertical={false} stroke="var(--border)" strokeDasharray="3 3" />
                <XAxis
                  dataKey="date"
                  tickFormatter={formatShortDate}
                  tickLine={false}
                  axisLine={false}
                  tick={{ fontSize: 11, fill: 'var(--muted-foreground)' }}
                  minTickGap={18}
                />
                <YAxis
                  yAxisId="rate"
                  domain={[0, 100]}
                  tickFormatter={(value: number) => `${Math.round(value)}%`}
                  tickLine={false}
                  axisLine={false}
                  width={44}
                  tick={{ fontSize: 11, fill: 'var(--muted-foreground)' }}
                />
                <YAxis yAxisId="count" orientation="right" tickLine={false} axisLine={false} width={32} tick={{ fontSize: 11, fill: 'var(--muted-foreground)' }} />
                <Tooltip
                  formatter={(value, name) =>
                    name === 'STP rate' ? formatPercent(Number(value)) : String(value)
                  }
                  labelFormatter={(label) => formatShortDate(String(label))}
                  contentStyle={{
                    borderRadius: 10,
                    border: '1px solid var(--border)',
                    background: 'var(--popover)',
                    fontSize: 12,
                    boxShadow: '0 8px 24px rgba(15,23,42,0.08)',
                  }}
                  labelStyle={{ color: 'var(--popover-foreground)' }}
                  itemStyle={{ color: 'var(--popover-foreground)' }}
                />
                <Line
                  yAxisId="rate"
                  type="monotone"
                  dataKey="stpRate"
                  name="STP rate"
                  stroke="var(--success)"
                  strokeWidth={1.8}
                  dot={false}
                  isAnimationActive={false}
                />
                <Line
                  yAxisId="count"
                  type="monotone"
                  dataKey="breaks"
                  name="Breaks"
                  stroke="var(--warning)"
                  strokeWidth={1.8}
                  dot={false}
                  isAnimationActive={false}
                />
              </LineChart>
            </ResponsiveContainer>
          </div>
        ) : (
          <EmptyState
            title="No reconciliation activity yet"
            description="The STP trend appears once payments are reconciled in the last 14 days."
          />
        )}
      </CardContent>
    </Card>
  )
}
