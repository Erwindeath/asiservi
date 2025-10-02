import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useToast } from 'vue-toastification'
import { useFormulariosStore } from '@/stores/formularios.store'
import { toISODate, toTimeSpan, fromTimeSpan } from '@/utils/formatters'
import type {
  FormularioFormData,
  RegistroFormData,
  CrearFormularioRequest,
  ActualizarFormularioRequest
} from '@/types'

export function useFormularioForm(formularioId?: number) {
  const router = useRouter()
  const toast = useToast()
  const store = useFormulariosStore()

  const form = ref<FormularioFormData>({
    destino: '',
    fechaDescongelacion: '',
    fechaProduccion: '',
    realizadoPor: '',
    revisadoPor: '',
    registros: []
  })

  const errores = ref<Record<string, string>>({})
  const cargando = ref(false)
  const guardando = ref(false)

  const esEdicion = computed(() => !!formularioId)

  function normalizarRegistro(record: RegistroFormData): RegistroFormData {
    return {
      id: record.id,
      numeroCoche: record.numeroCoche ?? '',
      codigoProducto: record.codigoProducto ?? '',
      horaInicioDescongelado: record.horaInicioDescongelado ?? '',
      temperaturaProducto: record.temperaturaProducto ?? '',
      temperaturaDuranteProceso: record.temperaturaDuranteProceso ?? '',
      horaInicioConsumo: record.horaInicioConsumo ?? '',
      horaFinalConsumo: record.horaFinalConsumo ?? '',
      observaciones: record.observaciones ?? ''
    }
  }

  async function cargarFormulario() {
    if (!formularioId) return

    cargando.value = true
    try {
      const formulario = await store.cargarFormularioPorId(formularioId)

      form.value = {
        destino: formulario.destino,
        fechaDescongelacion: toISODate(formulario.fechaDescongelacion) || '',
        fechaProduccion: toISODate(formulario.fechaProduccion) || '',
        realizadoPor: formulario.realizadoPor || '',
        revisadoPor: formulario.revisadoPor || '',
        registros: formulario.registros.map(r =>
          normalizarRegistro({
            id: r.id,
            numeroCoche: r.numeroCoche,
            codigoProducto: r.codigoProducto,
            horaInicioDescongelado: fromTimeSpan(r.horaInicioDescongelado),
            temperaturaProducto: r.temperaturaProducto,
            temperaturaDuranteProceso: r.temperaturaDuranteProceso ?? '',
            horaInicioConsumo: fromTimeSpan(r.horaInicioConsumo),
            horaFinalConsumo: fromTimeSpan(r.horaFinalConsumo),
            observaciones: r.observaciones || ''
          })
        )
      }
    } catch (error) {
      toast.error('Error al cargar el formulario')
      router.push('/formularios')
    } finally {
      cargando.value = false
    }
  }

  function agregarRegistro() {
    const registroVacio: RegistroFormData = {
      numeroCoche: '',
      codigoProducto: '',
      horaInicioDescongelado: '',
      temperaturaProducto: '',
      temperaturaDuranteProceso: '',
      horaInicioConsumo: '',
      horaFinalConsumo: '',
      observaciones: ''
    }

    form.value.registros.push(registroVacio)
  }

  function eliminarRegistro(index: number) {
    form.value.registros.splice(index, 1)
  }

  function validarTemperatura(valor: number): boolean {
    return valor >= -40 && valor <= 10
  }

  function validarFormulario(): boolean {
    errores.value = {}
    let valido = true

    if (!form.value.destino.trim()) {
      errores.value.destino = 'El destino es requerido'
      valido = false
    }

    if (!form.value.fechaProduccion) {
      errores.value.fechaProduccion = 'La fecha de produccion es requerida'
      valido = false
    }

    if (!form.value.fechaDescongelacion) {
      errores.value.fechaDescongelacion = 'La fecha de descongelacion es requerida'
      valido = false
    }
    if (form.value.registros.length === 0) {
      errores.value.registros = 'Debe agregar al menos un registro'
      toast.error('Debe agregar al menos un registro de temperatura')
      valido = false
    }

    form.value.registros.forEach((registro, index) => {
      if (!registro.numeroCoche) {
        errores.value[`registro${index}_numeroCoche`] = 'Requerido'
        valido = false
      }

      if (!registro.codigoProducto.trim()) {
        errores.value[`registro${index}_codigoProducto`] = 'Requerido'
        valido = false
      }

      if (!registro.horaInicioDescongelado) {
        errores.value[`registro${index}_horaInicioDescongelado`] = 'Requerido'
        valido = false
      }

      if (registro.temperaturaProducto === '' || registro.temperaturaProducto === null) {
        errores.value[`registro${index}_temperaturaProducto`] = 'Requerido'
        valido = false
      } else {
        const temp = Number(registro.temperaturaProducto)
        if (!validarTemperatura(temp)) {
          errores.value[`registro${index}_temperaturaProducto`] = 'Temperatura fuera de rango (-40�C a 10�C)'
          valido = false
        }
      }

      if (registro.temperaturaDuranteProceso === '' || registro.temperaturaDuranteProceso === null) {
        errores.value[`registro${index}_temperaturaDuranteProceso`] = 'Requerido'
        valido = false
      } else {
        const tempProceso = Number(registro.temperaturaDuranteProceso)
        if (!validarTemperatura(tempProceso)) {
          errores.value[`registro${index}_temperaturaDuranteProceso`] = 'Temperatura durante proceso fuera de rango (-40�C a 10�C)'
          valido = false
        }
      }
    })

    return valido
  }

  async function guardar() {
    if (!validarFormulario()) {
      toast.error('Por favor corrige los errores en el formulario')
      return
    }

    guardando.value = true

    try {
      if (esEdicion.value && formularioId) {
        const request: ActualizarFormularioRequest = {
          destino: form.value.destino,
          fechaDescongelacion: toISODate(form.value.fechaDescongelacion)!,
          fechaProduccion: toISODate(form.value.fechaProduccion)!,
          realizadoPor: form.value.realizadoPor || null,
          revisadoPor: form.value.revisadoPor || null,
          registros: form.value.registros.map(r => ({
            id: r.id,
            numeroCoche: Number(r.numeroCoche),
            codigoProducto: r.codigoProducto,
            horaInicioDescongelado: toTimeSpan(r.horaInicioDescongelado)!,
            temperaturaProducto: Number(r.temperaturaProducto),
            temperaturaDuranteProceso: Number(r.temperaturaDuranteProceso),
            horaInicioConsumo: toTimeSpan(r.horaInicioConsumo),
            horaFinalConsumo: toTimeSpan(r.horaFinalConsumo),
            observaciones: r.observaciones || null
          }))
        }

        await store.actualizarFormulario(formularioId, request)
        toast.success('Formulario actualizado correctamente')
      } else {
        const request: CrearFormularioRequest = {
          destino: form.value.destino,
          fechaDescongelacion: toISODate(form.value.fechaDescongelacion)!,
          fechaProduccion: toISODate(form.value.fechaProduccion)!,
          realizadoPor: form.value.realizadoPor || null,
          registros: form.value.registros.map(r => ({
            numeroCoche: Number(r.numeroCoche),
            codigoProducto: r.codigoProducto,
            horaInicioDescongelado: toTimeSpan(r.horaInicioDescongelado)!,
            temperaturaProducto: Number(r.temperaturaProducto),
            temperaturaDuranteProceso: Number(r.temperaturaDuranteProceso),
            horaInicioConsumo: toTimeSpan(r.horaInicioConsumo),
            horaFinalConsumo: toTimeSpan(r.horaFinalConsumo),
            observaciones: r.observaciones || null
          }))
        }

        await store.crearFormulario(request)
        toast.success('Formulario creado correctamente')
      }

      router.push('/formularios')
    } catch (error: any) {
      console.error('Error al guardar:', error)
      const mensaje = error.response?.data?.message || 'Error al guardar el formulario'
      toast.error(mensaje)
    } finally {
      guardando.value = false
    }
  }

  function volver() {
    router.push('/formularios')
  }

  return {
    form,
    errores,
    cargando,
    guardando,
    esEdicion,
    cargarFormulario,
    agregarRegistro,
    eliminarRegistro,
    guardar,
    volver
  }
}


