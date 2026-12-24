import { createRouter,createWebHistory } from 'vue-router'
import BookingList from './pages/BookingList.vue'
import BookingNew from './pages/BookingNew.vue'
import Login from './pages/Login.vue'
import BookingDetail from './pages/BookingDetail.vue'
import { initializeSession,user } from './session.js'
import { USE_MOCK } from './api/http.js'
const router=createRouter({
 history:createWebHistory(),
 routes:[
  {path:'/',name:'list',component:BookingList,meta:{auth:true}},
  {path:'/new',name:'new',component:BookingNew,meta:{auth:true,admin:true}},
  {path:'/bookings/:id',name:'detail',component:BookingDetail,meta:{auth:true}},
  {path:'/login',name:'login',component:Login},
  {path:'/:pathMatch(.*)*',redirect:'/'}
 ]
})
router.beforeEach(async to=>{
 if(USE_MOCK)return to.name==='detail'?{name:'list'}:true
 await initializeSession()
 if(to.meta.auth&&!user.value)return {name:'login'}
 if(to.meta.admin&&user.value?.role!=='Administrator')return {name:'list'}
 if(to.name==='login'&&user.value)return {name:'list'}
 return true
})
export default router
