import { useState, type FormEvent } from 'react'
import { postTransaction } from '../api/transactionsApi'
import type { TransactionStatus } from '../types/transaction'
import './AddTransactionPage.css'

const CURRENCIES = ['USD', 'EUR', 'GBP', 'ILS', 'JPY']
const STATUSES: TransactionStatus[] = ['Pending', 'Completed', 'Failed']
const BURST_SIZE = 100

function randomAmount() {
  return Math.round((Math.random() * 5000 + 1) * 100) / 100
}

function randomCurrency() {
  return CURRENCIES[Math.floor(Math.random() * CURRENCIES.length)]
}

function randomStatus(): TransactionStatus {
  return STATUSES[Math.floor(Math.random() * STATUSES.length)]
}

type SubmitState =
  | { kind: 'idle' }
  | { kind: 'submitting' }
  | { kind: 'success'; message: string }
  | { kind: 'error'; message: string }

function AddTransactionPage() {
  const [amount, setAmount] = useState('100')
  const [currency, setCurrency] = useState('USD')
  const [status, setStatus] = useState<TransactionStatus>('Completed')
  const [submitState, setSubmitState] = useState<SubmitState>({ kind: 'idle' })
  const [burstProgress, setBurstProgress] = useState<{ sent: number; total: number } | null>(null)

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setSubmitState({ kind: 'submitting' })
    try {
      const transaction = await postTransaction({ amount: Number(amount), currency, status })
      setSubmitState({ kind: 'success', message: `Sent ${transaction.transactionId.slice(0, 8)}` })
    } catch (error) {
      setSubmitState({ kind: 'error', message: error instanceof Error ? error.message : 'Failed to send transaction' })
    }
  }

  async function handleGenerate() {
    setSubmitState({ kind: 'submitting' })
    try {
      const transaction = await postTransaction({
        amount: randomAmount(),
        currency: randomCurrency(),
        status: randomStatus(),
      })
      setSubmitState({ kind: 'success', message: `Generated ${transaction.transactionId.slice(0, 8)}` })
    } catch (error) {
      setSubmitState({ kind: 'error', message: error instanceof Error ? error.message : 'Failed to generate transaction' })
    }
  }

  async function handleBurst() {
    setBurstProgress({ sent: 0, total: BURST_SIZE })
    let sent = 0
    let failed = 0

    await Promise.all(
      Array.from({ length: BURST_SIZE }, () =>
        postTransaction({ amount: randomAmount(), currency: randomCurrency(), status: randomStatus() })
          .then(() => {
            sent += 1
            setBurstProgress({ sent, total: BURST_SIZE })
          })
          .catch(() => {
            failed += 1
          }),
      ),
    )

    setSubmitState({
      kind: failed > 0 ? 'error' : 'success',
      message: `Burst complete: ${sent} sent${failed > 0 ? `, ${failed} failed` : ''}`,
    })
    setBurstProgress(null)
  }

  const isBusy = submitState.kind === 'submitting' || burstProgress !== null

  return (
    <div className="add-page">
      <h1>Transaction Simulator</h1>
      <p className="add-page__subtitle">Simulates the external system feeding transactions into the engine.</p>

      <form className="add-form" onSubmit={handleSubmit}>
        <label>
          Amount
          <input
            type="number"
            step="0.01"
            min="0.01"
            value={amount}
            onChange={(event) => setAmount(event.target.value)}
            required
          />
        </label>
        <label>
          Currency
          <select value={currency} onChange={(event) => setCurrency(event.target.value)}>
            {CURRENCIES.map((c) => (
              <option key={c} value={c}>{c}</option>
            ))}
          </select>
        </label>
        <label>
          Status
          <select value={status} onChange={(event) => setStatus(event.target.value as TransactionStatus)}>
            {STATUSES.map((s) => (
              <option key={s} value={s}>{s}</option>
            ))}
          </select>
        </label>
        <button type="submit" disabled={isBusy}>
          Send Transaction
        </button>
      </form>

      <div className="add-actions">
        <button type="button" onClick={handleGenerate} disabled={isBusy}>
          Generate Random
        </button>
        <button type="button" onClick={handleBurst} disabled={isBusy}>
          Burst ({BURST_SIZE})
        </button>
      </div>

      {burstProgress && (
        <p className="add-status">Sending burst: {burstProgress.sent}/{burstProgress.total}</p>
      )}
      {submitState.kind === 'success' && <p className="add-status add-status--success">{submitState.message}</p>}
      {submitState.kind === 'error' && <p className="add-status add-status--error">{submitState.message}</p>}
    </div>
  )
}

export default AddTransactionPage
