import React from 'react'
import Header from '../component/Header'
import SpecialtyMenu from '../component/SpecialtyMenu'
import TopDoctors from '../component/TopDoctors'

export default function Home() {
  return (
    <div className='mx-[193px] space-y-[100px] mt-2'>
      <Header/>
      <SpecialtyMenu/>
      <TopDoctors/>
    </div>
  )
}
