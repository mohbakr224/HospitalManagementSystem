import React, { useEffect, useState } from 'react'
import { specialityData } from '../assets/assets_frontend/assets'
import { useParams, useNavigate } from 'react-router-dom';
import axios from 'axios';
import doctormale from '../assets/assets_frontend/doc1.png';
import doctorfemale from '../assets/assets_frontend/doc2.png';
export default function Alldoctors() {
  const {department}= useParams();
  const [doctors, setDoctors] = useState([]);
  const Navigate=useNavigate();
  useEffect(() => 
  { 
    async function getDoctors(department) {
      let url;
      if(department==undefined)
        {
          
           url='https://localhost:7035/api/Doctor?PageSize=5&page=1';
        
        }
        else{
          url='https://localhost:7035/api/Doctor?PageSize=5&page=1&department='+department;
        
        }
           try
          {
            const response=await axios.get(url);
            setDoctors(response.data.data);
            console.log(response.data.data);
          }
          catch(error){console.log(error);}
        }
getDoctors(department);
    }, [department]);
      
  return (
    <div className='mx-[193px] mt-[58px]'>
      <p className='my-subtitle '>Browse through the doctors specialist.</p>
      <div className='flex gap-[30px]'>
        <div className=' w-1/4 space-y-[17px] '>
        {
          specialityData.map((item)=>
            (
              <div key={item.id} className={`w-full h-[52px] rounded-[8px] border ${item.speciality==department?"bg-[#5F6FFF]":"bg-white"}`} onClick={()=>{Navigate(`/alldoctors/${item.speciality}`)}}>
                <p className='my-subtitle ml-3 '>{item.speciality}</p>
              </div>
            ))
        }
        </div>
        <div className=' w-full'>
    { doctors.map((doctor)=>(
          <div className="card bg-base-100 w-[220px] shadow-sm ">
                        <figure className="h-3/4">
                            <img
                                src={doctor.gender == "male" ? doctormale : doctorfemale}  className='w-full h-full object-contain '/>
                        </figure>
                        <div className="card-body h-1/4">
                            <h2 className="card-title">{doctor.name}</h2>
                            <div class="flex items-center gap-1.5 text-emerald-500 font-medium text-sm">
                                <span class="w-2 h-2 rounded-full bg-emerald-500"></span>
                                <span>Available</span>
                            </div>
                            <p>{doctor.description}</p>
                            <div className="card-actions justify-end">
                            </div>
                        </div>
                    </div>
    ))
          
    }
        </div>

      </div>
    </div>
  )
}
