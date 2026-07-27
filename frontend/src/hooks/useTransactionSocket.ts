import { useEffect, useRef, useState } from 'react'
import { HubConnectionBuilder, HubConnectionState } from '@microsoft/signalr'
import type { Transaction } from '../types/transaction'

const HUB_URL = `${import.meta.env.VITE_API_BASE_URL}/hubs/transactions`

export function useTransactionSocket(onTransaction: (transaction: Transaction) => void) {
  const [connectionState, setConnectionState] = useState(HubConnectionState.Disconnected)
  const onTransactionRef = useRef(onTransaction)

  useEffect(() => {
    onTransactionRef.current = onTransaction
  })

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl(HUB_URL)
      .withAutomaticReconnect()
      .build()

    connection.on('transactionReceived', (transaction: Transaction) => {
      onTransactionRef.current(transaction)
    })

    connection.onreconnected(() => setConnectionState(HubConnectionState.Connected))
    connection.onreconnecting(() => setConnectionState(HubConnectionState.Reconnecting))
    connection.onclose(() => setConnectionState(HubConnectionState.Disconnected))

    connection.start()
      .then(() => setConnectionState(HubConnectionState.Connected))
      .catch((error: unknown) => console.error('SignalR connection failed', error))

    return () => {
      void connection.stop()
    }
  }, [])

  return connectionState
}
