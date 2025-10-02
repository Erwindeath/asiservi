<template>
  <div id="app" class="min-h-screen flex flex-col">
    <!-- Navbar -->
    <nav class="bg-white shadow-md sticky top-0 z-50">
      <div class="container-custom">
        <div class="flex items-center justify-between h-16">
          <!-- Logo y título -->
          <div class="flex items-center space-x-3">
            <div class="w-10 h-10 bg-primary-600 rounded-lg flex items-center justify-center">
              <ThermometerIcon class="w-6 h-6 text-white" />
            </div>
            <div>
              <h1 class="text-xl font-bold text-gray-900">Control de Temperaturas</h1>
              <p class="text-xs text-gray-500">Sistema de Gestión ASISERVY</p>
            </div>
          </div>

          <!-- Navegación Desktop -->
          <div class="hidden md:flex items-center space-x-4">
            <router-link
              to="/formularios"
              class="nav-link"
              active-class="nav-link-active"
            >
              <ClipboardListIcon class="w-5 h-5" />
              <span>Formularios</span>
            </router-link>
            <router-link
              to="/reportes"
              class="nav-link"
              active-class="nav-link-active"
            >
              <BarChart3Icon class="w-5 h-5" />
              <span>Reportes</span>
            </router-link>
          </div>

          <!-- Botón móvil -->
          <button
            @click="mobileMenuOpen = !mobileMenuOpen"
            class="md:hidden p-2 rounded-lg hover:bg-gray-100"
          >
            <MenuIcon v-if="!mobileMenuOpen" class="w-6 h-6" />
            <XIcon v-else class="w-6 h-6" />
          </button>
        </div>

        <!-- Menú móvil -->
        <transition name="slide-fade">
          <div v-if="mobileMenuOpen" class="md:hidden py-4 space-y-2">
            <router-link
              to="/formularios"
              class="mobile-nav-link"
              active-class="mobile-nav-link-active"
              @click="mobileMenuOpen = false"
            >
              <ClipboardListIcon class="w-5 h-5" />
              <span>Formularios</span>
            </router-link>
            <router-link
              to="/reportes"
              class="mobile-nav-link"
              active-class="mobile-nav-link-active"
              @click="mobileMenuOpen = false"
            >
              <BarChart3Icon class="w-5 h-5" />
              <span>Reportes</span>
            </router-link>
          </div>
        </transition>
      </div>
    </nav>

    <!-- Contenido principal -->
    <main class="flex-1 py-6 sm:py-8">
      <div class="container-custom">
        <router-view v-slot="{ Component, route }">
          <component :is="Component" :key="route.fullPath" />
        </router-view>
      </div>
    </main>

    <!-- Footer -->
    <footer class="bg-white border-t mt-auto">
      <div class="container-custom py-6">
        <div class="flex flex-col sm:flex-row justify-between items-center gap-4">
          <p class="text-sm text-gray-600">
            © {{ currentYear }} ASISERVY - Control de Temperaturas
          </p>
          <div class="flex items-center gap-4 text-sm text-gray-600">
            <span>Versión 1.0.0</span>
            <span class="hidden sm:inline">•</span>
            <a href="#" class="hover:text-primary-600 transition-colors">Ayuda</a>
          </div>
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import {
  ThermometerIcon,
  ClipboardListIcon,
  BarChart3Icon,
  MenuIcon,
  XIcon
} from 'lucide-vue-next'

const mobileMenuOpen = ref(false)
const currentYear = computed(() => new Date().getFullYear())
</script>

<style scoped>
.nav-link {
  @apply flex items-center gap-2 px-4 py-2 rounded-lg text-gray-700 
         hover:bg-gray-100 hover:text-primary-600 transition-all duration-200;
}

.nav-link-active {
  @apply bg-primary-50 text-primary-600 font-medium;
}

.mobile-nav-link {
  @apply flex items-center gap-3 px-4 py-3 rounded-lg text-gray-700 
         hover:bg-gray-100 hover:text-primary-600 transition-all duration-200;
}

.mobile-nav-link-active {
  @apply bg-primary-50 text-primary-600 font-medium;
}
</style>