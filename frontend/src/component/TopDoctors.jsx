import React, { useEffect, useState } from 'react';
import axios from 'axios';
import doctormale from '../assets/assets_frontend/doc1.png';
import doctorfemale from '../assets/assets_frontend/doc2.png';
export default function TopDoctors() {
    const [doctors, setDoctors] = useState([]);
    const [pagesize, setPagesize] = useState(5);
      async function more() 
        {
            setPagesize((prevPagesize) => prevPagesize + 5);
        }

    useEffect(() => {
        async function getallDoctors() {
            try {
                const response = await axios.get(
                    `https://localhost:7035/api/Doctor?PageSize=${pagesize}&page=1`
                );

                console.log("API RESPONSE:", response.data);

                setDoctors(response.data.data);
            } catch (error) {
                console.log("API ERROR:", error);
            }
        }
        getallDoctors();
    }, [pagesize]);

    return (
        <div className='text-center'>
            <p className='my-title '>Top Doctors</p>
            <p className='my-subtitle'>Simply browse through our extensive list of trusted doctors.</p>
            {
                doctors.map((doctor) =>
                (
                    <div className="card bg-base-100 w-[274px] h-[385px] shadow-sm">
                        <figure>
                            <img
                                src={doctor.gender == "male" ? doctormale : doctorfemale}  className='w-full h-full object-contain '/>
                        </figure>
                        <div className="card-body">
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
            <button><p className='my-subtitle' onClick={() => more()}>more</p></button>
        </div>
    );
}