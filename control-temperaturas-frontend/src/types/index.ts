// ============================================
// Tipos de Entidades
// ============================================

export interface FormularioControl {
  id: number
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor?: string | null
  revisadoPor?: string | null
  fechaCreacion: string
  totalRegistros: number
  registros: RegistroProducto[]
}

export interface RegistroProducto {
  id: number
  numeroCoche: number
  codigoProducto: string
  horaInicioDescongelado: string
  temperaturaProducto: number
  temperaturaDuranteProceso?: number | null
  horaInicioConsumo?: string | null
  horaFinalConsumo?: string | null
  observaciones?: string | null
}

// ============================================
// Tipos de DTOs (Request/Response)
// ============================================

export interface FormularioListResponse {
  id: number
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor?: string | null
  revisadoPor?: string | null
  totalRegistros: number
}

export interface FormularioResponse {
  id: number
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor?: string | null
  revisadoPor?: string | null
  fechaCreacion: string
  totalRegistros: number
  registros: RegistroProductoResponse[]
}

export interface RegistroProductoResponse {
  id: number
  numeroCoche: number
  codigoProducto: string
  horaInicioDescongelado: string
  temperaturaProducto: number
  temperaturaDuranteProceso?: number | null
  horaInicioConsumo?: string | null
  horaFinalConsumo?: string | null
  observaciones?: string | null
}

export interface CrearFormularioRequest {
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor?: string | null
  registros: CrearRegistroProductoRequest[]
}

export interface CrearRegistroProductoRequest {
  numeroCoche: number
  codigoProducto: string
  horaInicioDescongelado: string
  temperaturaProducto: number
  temperaturaDuranteProceso?: number | null
  horaInicioConsumo?: string | null
  horaFinalConsumo?: string | null
  observaciones?: string | null
}

export interface ActualizarFormularioRequest {
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor?: string | null
  revisadoPor?: string | null
  registros: ActualizarRegistroProductoRequest[]
}

export interface ActualizarRegistroProductoRequest {
  id?: number | null
  numeroCoche: number
  codigoProducto: string
  horaInicioDescongelado: string
  temperaturaProducto: number
  temperaturaDuranteProceso?: number | null
  horaInicioConsumo?: string | null
  horaFinalConsumo?: string | null
  observaciones?: string | null
}

export interface RevisarFormularioRequest {
  revisadoPor: string
}

// ============================================
// Tipos de API Response
// ============================================

export interface ApiResponse<T> {
  success: boolean
  message: string
  data?: T
  errors?: string[]
}

// ============================================
// Tipos de Filtros
// ============================================

export interface FormularioFilters {
  fechaInicio?: string | null
  fechaFin?: string | null
  destino?: string | null
}

// ============================================
// Tipos de Formularios (para Vue)
// ============================================

export interface FormularioFormData {
  destino: string
  fechaDescongelacion: string
  fechaProduccion: string
  realizadoPor: string
  revisadoPor: string
  registros: RegistroFormData[]
}

export interface RegistroFormData {
  id?: number
  numeroCoche: number | string
  codigoProducto: string
  horaInicioDescongelado: string
  temperaturaProducto: number | string
  temperaturaDuranteProceso: number | string
  horaInicioConsumo: string
  horaFinalConsumo: string
  observaciones: string
}

// ============================================
// Tipos de Estado (Store)
// ============================================

export interface FormulariosState {
  formularios: FormularioListResponse[]
  formularioActual: FormularioResponse | null
  loading: boolean
  error: string | null
}

export type SortOrder = 'asc' | 'desc'

export interface SortConfig {
  field: keyof FormularioListResponse
  order: SortOrder
}

export interface PaginationConfig {
  page: number
  pageSize: number
  total: number
}









