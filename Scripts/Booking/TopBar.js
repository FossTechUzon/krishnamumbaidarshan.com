import React from "react";
const Topbar = () => {
   return (
      <div className="app-header d-flex justify-content-between align-items-center">
         <div className="d-flex align-items-center">
            <button id="menuBtn" className="btn menu-btn">
            </button>
            <div className="d-flex align-items-center">
               <i className="bi bi-bus-front me-2 app-header-icon"></i>
               <span className="app-header-title">Mumbai Holidays Tours and Travels</span>
            </div>
         </div>
  {/* <button id="menuBtn" className="btn menu-btn"></button>
  <div className="d-flex align-items-center">
    <i className="bi bi-envelope-fill me-2 app-header-icon"></i>
    <a href="/home/contact" className="app-header-title text-decoration-none text-white">
      Contact Us
    </a>
  </div> */}


      </div>
   )
}

export default Topbar;