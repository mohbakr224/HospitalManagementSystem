import React, { useState } from 'react'
import { assets } from "../assets/assets_frontend/assets.js";
import { NavLink, useNavigate } from 'react-router-dom';

export default function Navbar() {
    const [token, setToken] = useState(true);
    const [menu, setMenu] = useState(false);
    const Navigate = useNavigate();
    return (
        <div className=" mx-[180px]  py-4 flex justify-between items-center px-[8px] border-b border-[#ADADAD]">
            <img src={assets.logo} alt="logo" className="w-[217px] h-[46px]" />
            <ul className="space-x-10 flex">
                <NavLink to="/"><p>HOME</p></NavLink>
                <NavLink to="/alldoctors"><p>ALL DOCTORS</p></NavLink>
                <NavLink to="/about"><p>ABOUT</p></NavLink>
                <NavLink to="/contact"><p>CONTACT</p></NavLink>
            </ul>
            <div >
                {
                    token ?
                    ( <div className="relative group">
                                <img src={assets.profile_pic} alt="profile" className="w-[50px] h-[50px] rounded-full" />
                                <ul className=" bg-[#F8F8F8] rounded-[4px] flex flex-col gap-1.5 justify-center items-center absolute right-0 mt-4 w-[218px] h-[140px] shadow-lg opacity-0 group-hover:opacity-100 transition-opacity duration-150 ">
                                    <p onClick={() => Navigate("/profile")}   className="hover:cursor-pointer hover:text-black hover:font-bold">PROFILE</p>
                                    <p onClick={() => Navigate("/mybooking")} className="hover:cursor-pointer hover:text-black hover:font-bold">MY BOOKING</p>
                                    <p onClick={() => setToken(false)} className="hover:cursor-pointer hover:text-black hover:font-bold" >LOGOUT</p>

                                </ul>
                            </div>)
                        :
                        (
                            <button
                                className="bg-[#5F6FFF] rounded-full px-6 py-3"
                                onClick={() => Navigate("/login")}
                            >
                               <span className="text-white"> Create Account</span>
                            </button>)
                      
                }
            </div>
        </div>
    )
}
