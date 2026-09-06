import React from 'react'
import { useNavigate } from 'react-router-dom'
import { specialityData } from '../assets/assets_frontend/assets'

export default function SpecialtyMenu() {

    const navigate = useNavigate();

    return (
        <div className="flex flex-col justify-center items-center">

            <p className="my-title">
                Find by Speciality
            </p>

            <p className="my-subtitle">
                Simply browse through our extensive list of trusted doctors.
            </p>

            <div className="grid grid-cols-2 gap-5 md:flex md:justify-center md:items-center">

                {specialityData.map((items) => (

                    <div
                        key={items.speciality}
                        className="transition-all hover:scale-110 text-center cursor-pointer"
                        onClick={() => navigate(`/alldoctors/${items.speciality}`)}
                    >
                        <img
                            src={items.image}
                            alt={items.speciality}
                            className="w-[110px] h-[110px] md:w-[130px] md:h-[100px]"
                        />

                        <p>
                            {items.speciality}
                        </p>
                    </div>

                ))}

            </div>
        </div>
    )
}