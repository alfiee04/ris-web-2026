const env=import.meta.env || {}
export const API_BASE_URL=(env.VITE_API_BASE_URL || 'http://localhost:5000').replace(/\/$/,'')
export const USE_MOCK=env.VITE_USE_MOCK==='true' || (!import.meta.env)
export class ApiError extends Error {
 constructor(message,status=null){super(message);this.name='ApiError';this.status=status}
}
export const errorMessage=(status,title)=>({
 400: title || 'Проверьте поля',
 401: 'Необходимо войти в систему',
 403: 'У вас нет права на это действие',
 404: 'Запись не найдена',
 409: title || 'Действие невозможно в текущем статусе',
 500: 'Сервер не смог обработать запрос'
}[status] || 'Ошибка HTTP '+status)
export async function apiRequest(path,method='GET',body){
 let res
 try{
  res=await fetch(API_BASE_URL+path,{method,credentials:'include',...(body!==undefined?{headers:{'Content-Type':'application/json'},body:JSON.stringify(body)}:{})})
 }catch{throw new ApiError('Нет связи с сервером')}
 if(!res.ok){
  let problem
  try{problem=await res.json()}catch{}
  throw new ApiError(errorMessage(res.status,problem?.title),res.status)
 }
 if(res.status===204)return null
 return await res.json()
}
