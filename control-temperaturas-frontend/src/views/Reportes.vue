<template>
  <div class="space-y-6">
    <!-- Header -->
    <PageHeader
      title="Reportes"
      subtitle="Estadísticas y análisis de registros de temperatura"
    />

    <!-- Filtros -->
    <div class="card">
      <h3 class="text-lg font-semibold text-gray-800 mb-4">Filtros de Búsqueda</h3>
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <div class="form-group mb-0">
          <label class="label">Fecha Inicio</label>
          <input
            v-model="filtros.fechaInicio"
            type="date"
            class="input"
            @change="cargarDatos"
          />
        </div>
        <div class="form-group mb-0">
          <label class="label">Fecha Fin</label>
          <input
            v-model="filtros.fechaFin"
            type="date"
            class="input"
            @change="cargarDatos"
          />
        </div>
        <div class="form-group mb-0">
          <label class="label">Destino</label>
          <input
            v-model="filtros.destino"
            type="text"
            class="input"
            placeholder="Filtrar por destino..."
            @input="cargarDatos"
          />
        </div>
      </div>
    </div>

    <!-- Loading -->
    <LoadingSpinner v-if="cargando" size="lg" message="Cargando estadísticas..." />

    <!-- Estadísticas -->
    <div v-else class="space-y-6">
      <!-- Cards de estadísticas -->
      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <EstadisticaCard
          label="Total Formularios"
          :value="totalFormularios"
          :icon="ClipboardListIcon"
          variant="blue"
        />
        <EstadisticaCard
          label="Total Registros"
          :value="totalRegistros"
          :icon="PackageIcon"
          variant="green"
        />
        <EstadisticaCard
          label="Temp. Promedio"
          value="-18.2°C"
          :icon="ThermometerIcon"
          variant="purple"
        />
        <EstadisticaCard
          label="Destinos"
          :value="totalDestinos"
          :icon="MapPinIcon"
          variant="amber"
        />
      </div>

      <!-- Tabla de destinos -->
      <div class="card">
        <h3 class="card-header">Registros por Destino</h3>
        <div v-if="registrosPorDestino.length > 0" class="table-container">
          <table class="table">
            <thead class="table-header">
              <tr>
                <th class="table-header-cell">Destino</th>
                <th class="table-header-cell text-center">Formularios</th>
                <th class="table-header-cell text-center">Registros</th>
                <th class="table-header-cell text-center">Temp. Promedio</th>
                <th class="table-header-cell text-center">Temp. Mínima</th>
                <th class="table-header-cell text-center">Temp. Máxima</th>
              </tr>
            </thead>
            <tbody class="table-body">
              <tr v-for="item in registrosPorDestino" :key="item.destino" class="table-row">
                <td class="table-cell font-semibold">{{ item.destino }}</td>
                <td class="table-cell text-center">{{ item.formularios }}</td>
                <td class="table-cell text-center">{{ item.registros }}</td>
                <td class="table-cell text-center">
                  <span class="font-semibold" :class="getTemperatureColor(item.tempPromedio)">
                    {{ formatTemperature(item.tempPromedio) }}
                  </span>
                </td>
                <td class="table-cell text-center text-blue-600 font-semibold">
                  {{ formatTemperature(item.tempMinima) }}
                </td>
                <td class="table-cell text-center text-red-600 font-semibold">
                  {{ formatTemperature(item.tempMaxima) }}
                </td>
              </tr>
            </tbody>
          </table>
        </div>
        <EmptyState
          v-else
          title="No hay datos"
          description="No hay datos para mostrar con los filtros aplicados"
        />
      </div>

      <!-- Últimos formularios -->
      <div class="card">
        <h3 class="card-header">Últimos Formularios Registrados</h3>
        <div v-if="ultimosFormularios.length > 0" class="space-y-3">
          <div
            v-for="formulario in ultimosFormularios"
            :key="formulario.id"
            class="flex items-center justify-between p-3 bg-gray-50 rounded-lg hover:bg-gray-100 transition-colors cursor-pointer"
            @click="verFormulario(formulario.id)"
          >
            <div>
              <p class="font-semibold text-gray-900">{{ formulario.destino }}</p>
              <p class="text-sm text-gray-600">
                {{ formatDate(formulario.fechaProduccion) }} • {{ formulario.totalRegistros }} registro(s)
              </p>
            </div>
            <ChevronRightIcon class="w-5 h-5 text-gray-400" />
          </div>
        </div>
        <EmptyState
          v-else
          title="No hay formularios"
          description="No hay formularios registrados"
        />
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted, onBeforeMount } from 'vue'
import { useRouter, onBeforeRouteEnter } from 'vue-router'
import { useReportes } from '@/composables/useReportes'
import { formatDate, formatTemperature, getTemperatureColor } from '@/utils/formatters'
import {
  ClipboardListIcon,
  PackageIcon,
  ThermometerIcon,
  MapPinIcon,
  ChevronRightIcon
} from 'lucide-vue-next'

// Componentes
import PageHeader from '@/components/PageHeader.vue'
import LoadingSpinner from '@/components/LoadingSpinner.vue'
import EmptyState from '@/components/EmptyState.vue'
import EstadisticaCard from '@/components/EstadisticaCard.vue'

const router = useRouter()

const {
  filtros,
  cargando,
  totalFormularios,
  totalRegistros,
  totalDestinos,
  registrosPorDestino,
  ultimosFormularios,
  cargarDatos
} = useReportes()

onBeforeMount(() => {
  cargarDatos()
})

onMounted(() => {
  cargarDatos()
})

function verFormulario(id: number) {
  router.push(`/formularios/${id}`)
}
</script>