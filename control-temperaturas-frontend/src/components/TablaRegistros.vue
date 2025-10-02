<template>
  <div class="table-container">
    <table class="table">
      <thead class="table-header">
        <tr>
          <th class="table-header-cell">No. Coche</th>
          <th class="table-header-cell">Codigo Producto</th>
          <th class="table-header-cell">Hora Inicio</th>
          <th class="table-header-cell">Temp. Producto</th>
          <th class="table-header-cell">Temp. Proceso</th>
          <th class="table-header-cell">Hora Consumo</th>
          <th class="table-header-cell">Hora Final</th>
          <th class="table-header-cell">Observaciones</th>
        </tr>
      </thead>
      <tbody class="table-body">
        <tr
          v-for="registro in registros"
          :key="registro.id"
          class="table-row"
        >
          <td class="table-cell font-semibold">{{ registro.numeroCoche }}</td>
          <td class="table-cell">{{ registro.codigoProducto }}</td>
          <td class="table-cell">{{ formatTime(registro.horaInicioDescongelado) }}</td>
          <td class="table-cell">
            <span class="font-semibold" :class="getTemperatureColor(registro.temperaturaProducto)">
              {{ formatTemperature(registro.temperaturaProducto) }}
            </span>
          </td>
          <td class="table-cell">
            <span class="font-semibold" :class="getTemperatureColor(registro.temperaturaDuranteProceso)">
              {{ formatTemperature(registro.temperaturaDuranteProceso ?? null) }}
            </span>
          </td>
          <td class="table-cell">{{ formatTime(registro.horaInicioConsumo) }}</td>
          <td class="table-cell">{{ formatTime(registro.horaFinalConsumo) }}</td>
          <td class="table-cell">
            <span class="text-sm text-gray-600">
              {{ registro.observaciones || '-' }}
            </span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<script setup lang="ts">
import type { RegistroProductoResponse } from '@/types'
import { formatTime, formatTemperature, getTemperatureColor } from '@/utils/formatters'

interface Props {
  registros: RegistroProductoResponse[]
}

defineProps<Props>()
</script>
