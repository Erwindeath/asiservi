import apiClient from './axios'
import type {
  FormularioListResponse,
  FormularioResponse,
  CrearFormularioRequest,
  ActualizarFormularioRequest,
  RevisarFormularioRequest,
  FormularioFilters,
  ApiResponse
} from '@/types'

export const formulariosService = {
  async obtenerTodos(filters: FormularioFilters = {}): Promise<FormularioListResponse[]> {
    try {
      const params = new URLSearchParams()
      
      if (filters.fechaInicio) {
        params.append('fechaInicio', filters.fechaInicio)
      }
      if (filters.fechaFin) {
        params.append('fechaFin', filters.fechaFin)
      }
      if (filters.destino) {
        params.append('destino', filters.destino)
      }

      const response = await apiClient.get<ApiResponse<FormularioListResponse[]>>(
        `/formularios?${params.toString()}`
      )
      return response.data.data || []
    } catch (error) {
      console.error('Error al obtener formularios:', error)
      throw error
    }
  },

  async obtenerPorId(id: number): Promise<FormularioResponse> {
    try {
      const response = await apiClient.get<ApiResponse<FormularioResponse>>(
        `/formularios/${id}`
      )
      return response.data.data!
    } catch (error) {
      console.error(`Error al obtener formulario ${id}:`, error)
      throw error
    }
  },

  async crear(formulario: CrearFormularioRequest): Promise<FormularioResponse> {
    try {
      const response = await apiClient.post<ApiResponse<FormularioResponse>>(
        '/formularios',
        formulario
      )
      return response.data.data!
    } catch (error) {
      console.error('Error al crear formulario:', error)
      throw error
    }
  },

  async actualizar(id: number, formulario: ActualizarFormularioRequest): Promise<FormularioResponse> {
    try {
      const response = await apiClient.put<ApiResponse<FormularioResponse>>(
        `/formularios/${id}`,
        formulario
      )
      return response.data.data!
    } catch (error) {
      console.error(`Error al actualizar formulario ${id}:`, error)
      throw error
    }
  },

  async revisar(id: number, payload: RevisarFormularioRequest): Promise<FormularioResponse> {
    try {
      const response = await apiClient.patch<ApiResponse<FormularioResponse>>(
        `/formularios/${id}/revisar`,
        payload
      )
      return response.data.data!
    } catch (error) {
      console.error(`Error al revisar formulario ${id}:`, error)
      throw error
    }
  },

  async eliminar(id: number): Promise<void> {
    try {
      await apiClient.delete(`/formularios/${id}`)
    } catch (error) {
      console.error(`Error al eliminar formulario ${id}:`, error)
      throw error
    }
  },
}

export default formulariosService


