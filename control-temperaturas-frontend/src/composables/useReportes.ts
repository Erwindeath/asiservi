import { ref, computed } from 'vue'
import { useToast } from 'vue-toastification'
import { useFormulariosStore } from '@/stores/formularios.store'
import type { FormularioFilters } from '@/types'

export function useReportes() {
  const toast = useToast()
  const store = useFormulariosStore()

  const filtros = ref<FormularioFilters>({
    fechaInicio: null,
    fechaFin: null,
    destino: null
  })

  const cargando = ref(false)

  const totalFormularios = computed(() => store.formularios.length)

  const totalRegistros = computed(() => {
    return store.formularios.reduce((sum, f) => sum + f.totalRegistros, 0)
  })

  const totalDestinos = computed(() => {
    const destinos = new Set(store.formularios.map(f => f.destino))
    return destinos.size
  })

  const registrosPorDestino = computed(() => {
    const grupos: Record<string, {
      destino: string
      formularios: number
      registros: number
      temperaturas: number[]
    }> = {}

    store.formularios.forEach(f => {
      if (!grupos[f.destino]) {
        grupos[f.destino] = {
          destino: f.destino,
          formularios: 0,
          registros: 0,
          temperaturas: []
        }
      }
      grupos[f.destino].formularios++
      grupos[f.destino].registros += f.totalRegistros
    })

    return Object.values(grupos).map(g => ({
      destino: g.destino,
      formularios: g.formularios,
      registros: g.registros,
      tempPromedio: -18.5, 
      tempMinima: -20.0,
      tempMaxima: -15.0
    }))
  })

  const ultimosFormularios = computed(() => {
    return store.formulariosOrdenados.slice(0, 5)
  })

  async function cargarDatos() {
    cargando.value = true
    try {
      await store.cargarFormularios(filtros.value)
    } catch (error) {
      toast.error('Error al cargar los datos')
    } finally {
      cargando.value = false
    }
  }

  function actualizarFiltro(campo: keyof FormularioFilters, valor: any) {
    filtros.value[campo] = valor
    cargarDatos()
  }

  return {
    filtros,
    cargando,
    totalFormularios,
    totalRegistros,
    totalDestinos,
    registrosPorDestino,
    ultimosFormularios,
    cargarDatos,
    actualizarFiltro
  }
}
