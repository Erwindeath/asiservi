import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

const routes: RouteRecordRaw[] = [
  {
    path: '/',
    name: 'Home',
    redirect: '/formularios'
  },
  {
    path: '/formularios',
    name: 'ListaFormularios',
    component: () => import('@/views/ListaFormularios.vue'),
    meta: {
      title: 'Lista de Formularios'
    }
  },
  {
    path: '/formularios/nuevo',
    name: 'NuevoFormulario',
    component: () => import('@/views/FormularioForm.vue'),
    meta: {
      title: 'Nuevo Formulario'
    }
  },
  {
    path: '/formularios/:id/editar',
    name: 'EditarFormulario',
    component: () => import('@/views/FormularioForm.vue'),
    props: true,
    meta: {
      title: 'Editar Formulario'
    }
  },
  {
    path: '/formularios/:id',
    name: 'DetalleFormulario',
    component: () => import('@/views/DetalleFormulario.vue'),
    props: true,
    meta: {
      title: 'Detalle del Formulario'
    }
  },
  {
    path: '/reportes',
    name: 'Reportes',
    component: () => import('@/views/Reportes.vue'),
    meta: {
      title: 'Reportes'
    }
  },
  {
    path: '/:pathMatch(.*)*',
    name: 'NotFound',
    component: () => import('@/views/NotFound.vue'),
    meta: {
      title: 'Página no encontrada'
    }
  }
]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes,
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) {
      return savedPosition
    } else {
      return { top: 0 }
    }
  }
})

router.beforeEach((to, from, next) => {
  document.title = to.meta.title 
    ? `${to.meta.title} | Control de Temperaturas` 
    : 'Control de Temperaturas'
  
  next()
})

export default router