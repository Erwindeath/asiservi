<template>
  <div class="flex items-center justify-center min-h-[60vh]">
    <div class="text-center">
      <div class="mb-6">
        <FileQuestionIcon class="w-24 h-24 mx-auto text-gray-400" />
      </div>
      <h1 class="text-6xl font-bold text-gray-800 mb-4">404</h1>
      <p class="text-xl text-gray-600 mb-8">Página no encontrada</p>
      <router-link to="/" class="btn btn-primary">
        <HomeIcon class="w-5 h-5" />
        Volver al inicio
      </router-link>
    </div>
  </div>
</template>

<script setup lang="ts">
import { FileQuestionIcon, HomeIcon } from 'lucide-vue-next'
</script>