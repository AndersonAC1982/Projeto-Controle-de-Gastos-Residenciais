import '../styles/LoadingSpinner.css'

type LoadingSpinnerProps = {
  message?: string
}

export function LoadingSpinner({ message = 'Carregando...' }: LoadingSpinnerProps) {
  return (
    <div className="loading-container">
      <div className="loading-spinner" />
      <p className="loading-message">{message}</p>
    </div>
  )
}