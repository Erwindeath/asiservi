<template>
  <div class="space-y-6">
    <!-- Header -->
    <div class="flex items-center gap-4">
      <button @click="volver" class="btn btn-secondary">
        <ArrowLeftIcon class="w-5 h-5" />
        Volver
      </button>
      <div>
        <h1 class="page-title">{{ esEdicion ? 'Editar Formulario' : 'Nuevo Formulario' }}</h1>
        <p class="page-subtitle">Complete la informacion del formulario</p>
      </div>
    </div>

    <!-- Loading inicial -->
    <div v-if="cargando" class="flex justify-center py-12">
      <div class="spinner spinner-lg"></div>
    </div>

    <!-- Formulario -->
    <form v-else @submit.prevent="guardar" class="space-y-6">
      <!-- Informacion General -->
      <div class="card">
        <h2 class="card-header">Informacion General</h2>
        <div class="grid grid-cols-1 md:grid-cols-2 gap-6">
          <div class="form-group">
            <label class="label label-required">Destino</label>
            <input
              v-model="form.destino"
              type="text"
              class="input"
              :class="{ 'input-error': errores.destino }"
              placeholder="Ej: PLANTA A"
              required
            />
            <p v-if="errores.destino" class="error-message">
              <AlertCircleIcon class="w-4 h-4" />
              {{ errores.destino }}
            </p>
          </div>

          <div class="form-group">
            <label class="label label-required">Fecha de Produccion</label>
            <input
              v-model="form.fechaProduccion"
              type="date"
              class="input"
              :class="{ 'input-error': errores.fechaProduccion }"
              required
            />
            <p v-if="errores.fechaProduccion" class="error-message">
              <AlertCircleIcon class="w-4 h-4" />
              {{ errores.fechaProduccion }}
            </p>
          </div>

          <div class="form-group">
            <label class="label label-required">Fecha de Descongelacion</label>
            <input
              v-model="form.fechaDescongelacion"
              type="date"
              class="input"
              :class="{ 'input-error': errores.fechaDescongelacion }"
              required
            />
            <p v-if="errores.fechaDescongelacion" class="error-message">
              <AlertCircleIcon class="w-4 h-4" />
              {{ errores.fechaDescongelacion }}
            </p>
          </div>

          <div class="form-group">
            <label class="label">Realizado por</label>
            <input
              v-model="form.realizadoPor"
              type="text"
              class="input"
              placeholder="Nombre del responsable"
            />
          </div>

          <div class="form-group md:col-span-2">
            <label class="label">Revisado por</label>
            <p v-if="form.revisadoPor" class="text-gray-700 font-medium">{{ form.revisadoPor }}</p>
            <p v-else class="text-sm text-gray-500">
              Este campo se completa desde la pantalla de detalle cuando el formulario es revisado.
            </p>
          </div>
        </div>
      </div>

      <!-- Registros de Temperatura -->
      <div class="card">
        <div class="flex items-center justify-between mb-4">
          <h2 class="text-xl font-bold text-gray-800">Registros de Temperatura</h2>
          <button
            type="button"
            @click="agregarRegistro"
            class="btn btn-sm btn-primary"
          >
            <PlusIcon class="w-4 h-4" />
            Agregar Registro
          </button>
        </div>

        <div v-if="errores.registros" class="alert alert-error mb-4">
          <AlertCircleIcon class="w-5 h-5" />
          {{ errores.registros }}
        </div>

        <div v-if="form.registros.length === 0" class="text-center py-8 text-gray-500 bg-gray-50 rounded-lg">
          <PackageIcon class="w-12 h-12 mx-auto mb-2 text-gray-400" />
          <p>No hay registros. Agrega al menos uno.</p>
        </div>

        <div v-else class="space-y-4">
          <div
            v-for="(registro, index) in form.registros"
            :key="index"
            class="bg-gray-50 p-4 rounded-lg border-2 border-gray-200 hover:border-primary-300 transition-colors"
          >
            <div class="flex items-center justify-between mb-3">
              <h3 class="font-semibold text-gray-700 flex items-center gap-2">
                <span class="w-8 h-8 bg-primary-600 text-white rounded-full flex items-center justify-center text-sm">
                  {{ index + 1 }}
                </span>
                Registro de Temperatura
              </h3>
              <button
                type="button"
                @click="eliminarRegistro(index)"
                class="text-red-600 hover:text-red-700 hover:bg-red-50 p-2 rounded transition-colors"
                title="Eliminar registro"
              >
                <TrashIcon class="w-5 h-5" />
              </button>
            </div>

            <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 xl:grid-cols-6 gap-4">
              <div class="form-group mb-0">
                <label class="label label-required">N° Coche</label>
                <input
                  v-model.number="registro.numeroCoche"
                  type="number"
                  class="input"
                  :class="{ 'input-error': errores[`registro${index}_numeroCoche`] }"
                  min="1"
                  placeholder="1"
                  required
                />
                <p v-if="errores[`registro${index}_numeroCoche`]" class="error-message">
                  {{ errores[`registro${index}_numeroCoche`] }}
                </p>
              </div>

              <div class="form-group mb-0">
                <label class="label label-required">Codigo Producto</label>
                <input
                  v-model="registro.codigoProducto"
                  type="text"
                  class="input"
                  :class="{ 'input-error': errores[`registro${index}_codigoProducto`] }"
                  placeholder="PROD-001"
                  required
                />
                <p v-if="errores[`registro${index}_codigoProducto`]" class="error-message">
                  {{ errores[`registro${index}_codigoProducto`] }}
                </p>
              </div>

              <div class="form-group mb-0">
                <label class="label label-required">Hora Inicio</label>
                <input
                  v-model="registro.horaInicioDescongelado"
                  type="time"
                  class="input"
                  :class="{ 'input-error': errores[`registro${index}_horaInicioDescongelado`] }"
                  required
                />
                <p v-if="errores[`registro${index}_horaInicioDescongelado`]" class="error-message">
                  {{ errores[`registro${index}_horaInicioDescongelado`] }}
                </p>
              </div>

              <div class="form-group mb-0">
                <label class="label label-required">Temp. Producto (°C)</label>
                <input
                  v-model.number="registro.temperaturaProducto"
                  type="number"
                  step="0.1"
                  class="input"
                  :class="{ 'input-error': errores[`registro${index}_temperaturaProducto`] }"
                  placeholder="-18.5"
                  min="-40"
                  max="10"
                  required
                />
                <p v-if="errores[`registro${index}_temperaturaProducto`]" class="error-message">
                  {{ errores[`registro${index}_temperaturaProducto`] }}
                </p>
              </div>

              <div class="form-group mb-0">
                <label class="label label-required">Temp. Proceso (°C)</label>
                <input
                  v-model.number="registro.temperaturaDuranteProceso"
                  type="number"
                  step="0.1"
                  class="input"
                  :class="{ 'input-error': errores[`registro${index}_temperaturaDuranteProceso`] }"
                  placeholder="-16.0"
                  min="-40"
                  max="10"
                  required
                />
                <p v-if="errores[`registro${index}_temperaturaDuranteProceso`]" class="error-message">
                  {{ errores[`registro${index}_temperaturaDuranteProceso`] }}
                </p>
              </div>

              <div class="form-group mb-0">
                <label class="label">Hora Inicio Consumo</label>
                <input
                  v-model="registro.horaInicioConsumo"
                  type="time"
                  class="input"
                />
              </div>

              <div class="form-group mb-0">
                <label class="label">Hora Final Consumo</label>
                <input
                  v-model="registro.horaFinalConsumo"
                  type="time"
                  class="input"
                />
              </div>

              <div class="form-group mb-0 sm:col-span-2">
                <label class="label">Observaciones</label>
                <input
                  v-model="registro.observaciones"
                  type="text"
                  class="input"
                  placeholder="Observaciones opcionales"
                />
              </div>
            </div>
          </div>
        </div>
      </div>

      <!-- Botones de accion -->
      <div class="card-footer">
        <button
          type="button"
          @click="volver"
          class="btn btn-secondary"
          :disabled="guardando"
        >
          Cancelar
        </button>
        <button
          type="submit"
          class="btn btn-success"
          :disabled="guardando"
        >
          <SaveIcon class="w-5 h-5" />
          {{ guardando ? 'Guardando...' : esEdicion ? 'Actualizar' : 'Guardar' }}
        </button>
      </div>
    </form>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, watch } from 'vue'
import { useRoute } from 'vue-router'
import { useFormularioForm } from '@/composables/useFormularioForm'
import {
  ArrowLeftIcon,
  PlusIcon,
  TrashIcon,
  SaveIcon,
  PackageIcon,
  AlertCircleIcon
} from 'lucide-vue-next'

const route = useRoute()
const formularioId = computed(() => (route.params.id ? Number(route.params.id) : undefined))

const {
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
} = useFormularioForm(formularioId.value)

onMounted(() => {
  if (formularioId.value) {
    cargarFormulario()
  }
})

watch(formularioId, (newId, oldId) => {
  if (newId !== oldId && newId) {
    cargarFormulario()
  }
})
</script>