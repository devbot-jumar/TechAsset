import Typography from '@mui/material/Typography'
import Paper from '@mui/material/Paper'

export default function DashboardPage() {
  return (
    <Paper sx={{ p: 3 }}>
      <Typography variant="h5" gutterBottom>
        Activos
      </Typography>
      <Typography color="text.secondary">
        Aquí irá la tabla de activos (alta, búsqueda, filtros, estado, asignación). Pendiente de construir cuando
        arranquemos las pantallas de negocio sobre esta base.
      </Typography>
    </Paper>
  )
}
