import { mockGet,mockCreate } from './mockBookings.js'
import { apiRequest,USE_MOCK,ApiError,errorMessage } from './http.js'
export {USE_MOCK,ApiError}
export function unwrap(response){
 if(response.ok)return response.data
 throw new ApiError(errorMessage(response.status),response.status)
}
export async function getBookings(scenario='normal'){
 if(USE_MOCK&&scenario!=='offline')return unwrap(await mockGet({scenario}))
 return apiRequest('/api/bookings')
}
export async function createBooking(body,scenario='normal'){
 if(USE_MOCK&&scenario!=='offline')return unwrap(await mockCreate(body,{scenario}))
 return apiRequest('/api/bookings','POST',body)
}
export const getBooking=id=>apiRequest('/api/bookings/'+id)
export const assignBooking=(id,assigneeUserId)=>apiRequest('/api/bookings/'+id+'/assignee','PATCH',{assigneeUserId})
export const setBookingStatus=(id,status)=>apiRequest('/api/bookings/'+id+'/status','PATCH',{status})
export const getEvents=()=>USE_MOCK?Promise.resolve([{id:1,name:'Вечерний спектакль'},{id:2,name:'Джазовый концерт'},{id:3,name:'Классический концерт'}]):apiRequest('/api/events')
export const getCashiers=()=>apiRequest('/api/users/cashiers')
