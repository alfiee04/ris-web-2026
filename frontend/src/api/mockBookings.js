import { validateBooking } from '../validation.js'
export const initialBookings=[
 {id:1,number:'BR-0001',title:'Бронь на вечер спектакля',eventId:1,description:'Два места на вечерний спектакль.',status:'New',createdByUserId:1,assigneeUserId:null},
 {id:2,number:'BR-0002',title:'Бронь на джазовый концерт',eventId:2,description:'Один билет для посетителя.',status:'InProgress',createdByUserId:1,assigneeUserId:2}
]
let data=initialBookings.map(item=>({...item})),nextId=3
const delay=()=>new Promise(resolve=>setTimeout(resolve,500))
const response=(status,data)=>({ok:status>=200&&status<300,status,data})
export async function mockGet({scenario='normal'}={}){
 await delay()
 if(scenario==='500') return response(500,{message:'Учебный отказ mock'})
 if(scenario==='empty') return response(200,[])
 return response(200,data.map(item=>({...item})))
}
export async function mockCreate(body,{scenario='normal'}={}){
 await delay()
 if(scenario==='500') return response(500,{message:'Учебный отказ mock'})
 if(scenario==='400') return response(400,{message:'Учебный отказ mock'})
 const {errors,body:valid}=validateBooking(body)
 if(Object.keys(errors).length || ![1,2,3].includes(valid.eventId)) return response(400,{message:'Проверьте поля',errors})
 const id=nextId++
 const item={id,number:'BR-'+String(id).padStart(4,'0'),...valid,status:'New',createdByUserId:1,assigneeUserId:null}
 data.push(item)
 return response(201,{...item})
}
