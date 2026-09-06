import React from 'react'
import { assets } from '../assets/assets_frontend/assets'

export default function Header() {
    return (
        <div className="
            bg-[#5F6FFF]
            rounded-xl
            w-full
            h-auto
            flex
            flex-col
            gap-6
            md:w-382
            md:h-174.5
            md:flex-row
            md:justify-between
            md:items-center
        ">

            <div className="
                w-full
                md:w-1/2
            ">
                <h2 className="
                    font-outfit
                    font-semibold
                    text-white
                    text-3xl
                    sm:text-4xl
                    md:text-[63px]
                    ml-5
                    sm:ml-8
                    md:ml-[50px]
                ">
                    Book Appointment <br />
                    With Trusted Doctors
                </h2>

                <div className="
                mt-4
                    flex
                    flex-col
                    sm:flex-row
                    gap-4
                    ml-5
                    sm:ml-8
                    md:ml-[50px]
                ">
                    <img
                        src={assets.group_profiles}
                        alt="Doctors"
                        className="w-[120px] h-[50px]"
                    />

                    <p className="
                        w-auto
                        h-auto
                        md:w-[573px]
                        md:h-[90px]
                
                        text-white
                        font-light
                    ">
                        Simply browse through our extensive list of trusted doctors,<br className="hidden md:block" />
                        schedule your appointment hassle-free.
                    </p>
                </div>

                <div>
                    <a className="
                        bg-white
                        rounded-[47px]
                        w-[210px]
                        h-[63px]
                        ml-5
                        sm:ml-8
                        md:ml-[50px]
                        mt-4
                        flex
                        items-center
                        justify-center
                        gap-3
                        transition-all
                        duration-300
                        hover:scale-110
                    ">
                        Book appointment
                          <img
                            src={assets.arrow_icon}
                            alt=""
                            className="w-4"
                        />
                    </a>
                </div>
            </div>

            <div className="
                w-full
                h-[300px]
                relative
                md:w-1/2
                md:h-full
            ">
                <img
                    src={assets.header_img}
                    alt="header"
                    className="
                        animate-[fadeInUp_0.8s_ease-out]
                        absolute
                        bottom-0
                        right-1/2
                        translate-x-1/2
                        w-[350px]
                        h-auto
                        md:right-20
                        md:translate-x-0
                        md:w-[600px]
                        md:h-[500px]
                    "
                />
            </div>

        </div>
    )
}