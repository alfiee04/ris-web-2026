import { ref } from 'vue'
import { apiRequest, USE_MOCK } from './api/http.js'
export const user=ref(null)
let initialized=false
let pending
export const roleNames={Administrator:'Администратор',Cashier:'Кассир',Manager:'Руководитель'}
export async function initializeSession(){
 if(initialized||USE_MOCK)return
 if(pending)return pending
 pending=(async()=>{
  try{user.value=await apiRequest('/api/auth/me')}
  catch{user.value=null}
  finally{initialized=true;pending=null}
 })()
 return pending
}
export async function signIn(login,password){
 user.value=await apiRequest('/api/auth/login','POST',{login,password});initialized=true
 return user.value
}
export async function signOut(){
 await apiRequest('/api/auth/logout','POST')
 user.value=null;initialized=true
}
