import React, { useState, useEffect } from 'react';
import axios from 'axios';
import DatePicker from 'react-datepicker';
import Topbar from './TopBar';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { zodResolver } from '@hookform/resolvers/zod';

const App = ({ rules }) => {
    const [isAcBus, setIsAcBus] = useState(true);
    const [selectedBreakfast, setSelectedBreakfast] = useState("");
    const [totalPrice, setTotalPrice] = useState(300);
    const [routePickupPoints, setRoutePickupPoints] = useState([]);
    const [pickupPointsForRoute, setPickupPointsForRoute] = useState([]);
    const [lunchOptions, setLunchOptions] = useState([]);
    const [breakfastOptions, setBreakfastOptions] = useState([]);
    const [pickupPointPrice, setPickupPointPrice] = useState(0);
    const [showBookingForm, setShowBookingForm] = useState(true);
    const [showAddressForm, setShowAddressForm] = useState(false);
    const [showSummaryPage, setShowSummaryPage] = useState(false);
    const [savedAddress, setSavedAddress] = useState(null);
    const [promoCode, setPromoCode] = useState("");
    const [appliedPromo, setAppliedPromo] = useState(null);
    const [promoError, setPromoError] = useState("");
    const [discountAmount, setDiscountAmount] = useState(0);
    const [formError, setFormError] = useState("");
    const [isLunchChecked, setIsLunchChecked] = useState(false);
    const [isLunchDropdownOpen, setIsLunchDropdownOpen] = useState(false);
    const [isTravelPointDropdownOpen, setIsTravelPointDropdownOpen] = useState(false);
    const [isPickupPointDropdownOpen, setIsPickupPointDropdownOpen] = useState(false);
    const [isBreakfastDropdownOpen, setIsBreakfastDropdownOpen] = useState(false);
    const [isPaymentDropdownOpen, setIsPaymentDropdownOpen] = useState(false);

    const schema = z.object({
        travelDate: z.string().min(1, 'Travel date is required.').refine((v) => {
            const d = new Date(v);
            if (isNaN(d.getTime())) return false;
            const today = new Date();
            today.setHours(0, 0, 0, 0);
            return d >= today;
        }, { message: 'Travel date cannot be in the past.' }),
        selectedTravelPoint: z.string().min(1, 'Travel point is required.'),
        selectedPickupPoint: z.string().min(1, 'Pickup point is required.'),
        numberOfPassengers: z.coerce.number().int('Enter a whole number.').min(1, 'Enter at least 1 passenger.').max(50, 'Maximum 50 passengers allowed.'),
        selectedLunch: z.string().optional(),
        fullName: z.string().trim().min(1, 'Full name is required.').regex(/^[A-Za-z\s]+$/, 'Only letters and spaces are allowed.'),
        mobileNumber: z.string().trim().min(1, 'Mobile number is required.').regex(/^[6-9]\d{9}$/i, 'Enter a valid 10-digit Indian mobile number.'),
        email: z.string().trim().min(1, 'Email is required.').email('Enter a valid email address.'),
        paymentGateway: z.string().optional()
    });

    const { register, handleSubmit, formState: { errors, isValid, isSubmitting }, setValue, watch, trigger } = useForm({
        resolver: zodResolver(schema),
        mode: 'onChange',
        defaultValues: {
            travelDate: '',
            selectedTravelPoint: '',
            selectedPickupPoint: '',
            numberOfPassengers: 1,
            selectedLunch: '',
            fullName: '',
            mobileNumber: '',
            email: '',
            paymentGateway: 'paytm'
        }
    });

    const travelDate = watch('travelDate');
    const selectedTravelPoint = watch('selectedTravelPoint');
    const selectedPickupPoint = watch('selectedPickupPoint');
    const numberOfPassengers = watch('numberOfPassengers');
    const selectedLunch = watch('selectedLunch');
    const fullName = watch('fullName');
    const mobileNumber = watch('mobileNumber');
    const email = watch('email');
    const paymentGateway = watch('paymentGateway') || 'paytm';

    const singlePrice = 50;
    const selectedBreakfastOption = breakfastOptions.find(b => b.id == selectedBreakfast);
    const breakfastPrice = selectedBreakfastOption ? selectedBreakfastOption.price : 0;


    const onSubmit = async () => {
        setFormError("");
        if (totalPrice - discountAmount <= 0) {
            setFormError('Calculated amount is invalid.');
            return;
        }
        try {
            var payload = {
                TravelRouteId: selectedTravelPoint,
                amount: totalPrice - discountAmount,
                fullName: fullName,
                mobileNumber: mobileNumber,
                email: email,
                numberOfPassengers: numberOfPassengers,
                pickupPointId: selectedPickupPoint,
                travelDate: travelDate,
                isAcBus: isAcBus,
                LunchId: parseInt(selectedLunch) || 0
            };

            const endpoint = paymentGateway === 'phonepe' ? '/BookNow/StartPhonePePayment' : '/BookNow/StartPaytmPayment';
            const resp = await axios.post(endpoint, payload);
            if (resp.data && resp.data.paymentUrl) {
                window.location.href = resp.data.paymentUrl;
            } else {
                setFormError('Payment initialization failed.');
            }
        } catch (error) {
            setFormError(error.response?.data?.message || 'Payment initialization failed.');
        }
    };


    useEffect(() => {
        const fetchRoutes = async () => {
            try {
                const resp = await axios.get('/BookNow/TravelPickUpPoint');
                if (resp && resp.data) {
                    setRoutePickupPoints(resp.data);
                }
            } catch (error) {
                console.error("Error fetching routes:", error);
            }
        };

        fetchRoutes();
    }, []);

    useEffect(() => {
        if (!selectedTravelPoint) {
            setPickupPointsForRoute([]);
            setValue('selectedPickupPoint', '');
            return;
        }

        const fetchPickupPoints = async () => {
            try {
                const response = await axios.get(`/BookNow/PickUpPoint?travelRouteId=${selectedTravelPoint}`);
                if (response && response.data) {
                    setPickupPointsForRoute(response.data);
                    if (response.data.length > 0) {
                        setValue('selectedPickupPoint', response.data[0].id.toString());
                        trigger('selectedPickupPoint');
                    }
                }
            } catch (error) {
                console.error("Error fetching pickup points:", error);
            }
        };

        fetchPickupPoints();
    }, [selectedTravelPoint, setValue]);

    useEffect(() => {
        const fetchMeals = async () => {
            try {
                const resp = await axios.get('/BookNow/GetMeal');
                if (resp && resp.data && resp.data.length > 0) {
                    setLunchOptions(resp.data);
                    if (!watch('selectedLunch')) {
                        setValue('selectedLunch', resp.data[0].id.toString());
                    }
                }
            } catch (error) {
                console.error("Error fetching meals:", error);
            }
        };

        const fetchBreakfasts = async () => {
            try {
                const resp = await axios.get('/BookNow/GetBreakfast');
                if (resp && resp.data) {
                    setBreakfastOptions(resp.data);
                }
            } catch (error) {
                console.error("Error fetching breakfasts:", error);
            }
        };

        fetchMeals();
        fetchBreakfasts();
    }, []);

    useEffect(() => {
        const passengers = numberOfPassengers && numberOfPassengers > 0 ? numberOfPassengers : 1;
        const baseBusPrice = isAcBus ? 300 : 250;
        const currentMealPerPerson = isLunchChecked ? 200 : 0;
        const defaultTotal = (baseBusPrice + currentMealPerPerson) * passengers;

        if (
            selectedTravelPoint &&
            selectedPickupPoint &&
            numberOfPassengers > 0
        ) {
            const fetchPrice = async () => {
                try {
                    const resp = await axios.get('/BookNow/GetPrice', {
                        params: {
                            isAcBus,
                            pickupPointId: selectedPickupPoint,
                            numberOfPassengers,
                            id: selectedTravelPoint,
                            lunchId: isLunchChecked ? 6 : 0
                        }
                    });
                    if (resp && resp.data && typeof resp.data.totalPrice === 'number') {
                        setTotalPrice(resp.data.totalPrice);
                    } else {
                        setTotalPrice(defaultTotal);
                    }
                } catch (error) {
                    setTotalPrice(defaultTotal);
                }
            };
            fetchPrice();
        } else {
            setTotalPrice(defaultTotal);
        }
    }, [isAcBus, selectedPickupPoint, numberOfPassengers, selectedTravelPoint, isLunchChecked]);

    useEffect(() => {
        const handleClickOutside = (event) => {
            if (isLunchDropdownOpen && !event.target.closest('.custom-dropdown-lunch')) {
                setIsLunchDropdownOpen(false);
            }
            if (isTravelPointDropdownOpen && !event.target.closest('.custom-dropdown-travel')) {
                setIsTravelPointDropdownOpen(false);
            }
            if (isPickupPointDropdownOpen && !event.target.closest('.custom-dropdown-pickup')) {
                setIsPickupPointDropdownOpen(false);
            }
            if (isBreakfastDropdownOpen && !event.target.closest('.custom-dropdown-breakfast')) {
                setIsBreakfastDropdownOpen(false);
            }
            if (isPaymentDropdownOpen && !event.target.closest('.custom-dropdown-payment')) {
                setIsPaymentDropdownOpen(false);
            }
        };

        if (isLunchDropdownOpen || isTravelPointDropdownOpen || isPickupPointDropdownOpen || isBreakfastDropdownOpen || isPaymentDropdownOpen) {
            document.addEventListener('mousedown', handleClickOutside);
        }

        return () => {
            document.removeEventListener('mousedown', handleClickOutside);
        };
    }, [isLunchDropdownOpen, isTravelPointDropdownOpen, isPickupPointDropdownOpen, isBreakfastDropdownOpen, isPaymentDropdownOpen]);

    const handleBookingSubmit = handleSubmit(() => {
        setShowAddressForm(true);
    });
    const onError = (errs) => {
        setFormError('Please fix the highlighted fields.');
        const firstField = Object.keys(errs)[0];
        if (firstField) {
            const el = document.querySelector(`[name="${firstField}"]`);
            if (el && typeof el.scrollIntoView === 'function') {
                el.scrollIntoView({ behavior: 'smooth', block: 'center' });
            }
        }
    };

    const handleAddressSubmit = async (e) => {
        e.preventDefault();
        try {
            const saveResp = await axios.post('/BookNow/SaveAddress', {
                fullName,
                mobileNumber,
                email,
            });
            console.log("SaveAddress response:", saveResp.data);

            const addressResp = await axios.get('/BookNow/GetAddressByIp');
            console.log("GetAddressByIp response:", addressResp.data);

            setSavedAddress(addressResp.data);
            setShowSummaryPage(true);

        } catch (error) {
            setFormError(error.response?.data?.message || 'Unable to save address.');
            console.error("Error submitting address:", error);
        }
    };
    const handleCompleteBooking = handleSubmit(onSubmit, onError);

    return (
        <>
            <style>{`
                #react-booking-app .text-primary-color { color: #09425A !important; }
                #react-booking-app .bg-primary-color { background-color: #09425A !important; }
                #react-booking-app .custom-dropdown-toggle {
                    border: 2px solid #dee2e6;
                    border-radius: 0.5rem;
                    padding: 0.75rem 1rem;
                    cursor: pointer;
                    background: white;
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    transition: all 0.2s;
                }
                #react-booking-app .custom-dropdown-toggle:hover { border-color: #09425A; }
                #react-booking-app .custom-dropdown-menu {
                    position: absolute;
                    z-index: 1000;
                    background: white;
                    border: 1px solid #dee2e6;
                    border-radius: 0.5rem;
                    width: 100%;
                    box-shadow: 0 10px 15px -3px rgba(0,0,0,0.1);
                    margin-top: 4px;
                    max-height: 250px;
                    overflow-y: auto;
                }
                #react-booking-app .custom-dropdown-option {
                    padding: 0.75rem 1rem;
                    cursor: pointer;
                    transition: background 0.2s;
                }
                #react-booking-app .custom-dropdown-option:hover { background: #f8f9fa; color: #09425A; }
                #react-booking-app .custom-dropdown-option.selected { background: #09425A; color: white; }
                #react-booking-app .search-card {
                    background: white;
                    border-radius: 1.5rem;
                    box-shadow: 0 40px 100px -20px rgba(9, 66, 90, 0.15);
                    padding: 3rem;
                    width: 100%;
                    border: 1px solid rgba(9, 66, 90, 0.05);
                }
                #react-booking-app .pulse-animation:hover {
                    transform: translateY(-3px);
                    box-shadow: 0 15px 30px rgba(9, 66, 90, 0.25) !important;
                }
                #react-booking-app .form-control {
                    border-radius: 0.75rem;
                    padding: 0.8rem 1.2rem;
                    font-size: 1rem;
                    border: 2px solid #eef2f5;
                    transition: all 0.3s ease;
                    color: #444;
                }
                #react-booking-app .form-control:focus {
                    border-color: #09425A;
                    box-shadow: 0 0 0 4px rgba(9, 66, 90, 0.1);
                    background-color: #fff;
                }
                #react-booking-app .form-label-crisp {
                    font-size: 0.85rem;
                    font-weight: 700;
                    text-transform: uppercase;
                    letter-spacing: 0.05em;
                    color: #6c757d;
                    margin-bottom: 0.75rem !important;
                    display: flex;
                    align-items: center;
                    gap: 0.5rem;
                }
                #react-booking-app .badge.bg-primary { background-color: #09425A !important; padding: 0.5em 0.8em; }
                #react-booking-app .uppercase { text-transform: uppercase; letter-spacing: 1px; }
                
                @media (max-width: 768px) {
                    #react-booking-app .search-card { 
                        padding: 1rem 0.75rem; 
                        margin: 0 !important;
                        border-radius: 0 !important;
                        border-left: none !important;
                        border-right: none !important;
                        box-shadow: none !important;
                    }
                    #react-booking-app.booking-wrapper {
                        padding: 0 !important;
                    }
                    #react-booking-app .border-end {
                        border-right: none !important;
                        border-bottom: 1px solid #dee2e6;
                        padding-bottom: 2rem;
                        margin-bottom: 2rem;
                    }
                    #react-booking-app .px-lg-5.px-md-4 {
                        padding-left: 0.75rem !important;
                        padding-right: 0.75rem !important;
                    }
                }

                #react-booking-app .container-fluid {
                    padding-left: 0 !important;
                    padding-right: 0 !important;
                    max-width: 100% !important;
                    box-sizing: border-box !important;
                }
            `}</style>
            <div id="react-booking-app" className="booking-wrapper"
                style={{
                    display: "flex",
                    justifyContent: "center",
                    alignItems: "flex-start",
                    minHeight: "auto",
                    padding: "20px",
                    width: "100%",
                }}
            >
                <div className="container-fluid">
                    <div className="row g-4">
                        <div className="col-12">
                            <div className="search-card">
                                <h5 className='text-primary-color mb-4 fw-bold text-center border-bottom pb-3' style={{fontSize: '1.
', letterSpacing: '0.5px', textTransform: 'uppercase', textShadow: '0 1px 2px rgba(0,0,0,0.1)'}}>
                                    <i className='bi bi-stars me-2' style={{color: '#ffbd30'}}></i> 
                                    <span style={{background: 'linear-gradient(135deg, #09425A 0%, #0a5470 100%)', WebkitBackgroundClip: 'text', WebkitTextFillColor: 'transparent', fontWeight: '800'}}>
                                        Seamless Travel Booking Experience
                                    </span>
                                </h5>

                                {showBookingForm && (
                                    <form onSubmit={handleBookingSubmit} className="form-horizontal">
                                        <div className="row g-0">
                                            {/* Section 1: Trip Details */}
                                            <div className="col-lg-6 col-md-6 border-end px-lg-5 px-md-4 mb-4 mb-lg-0">
                                                <h6 className="fw-bold mb-4 text-primary-color d-flex align-items-center">
                                                    <span className="badge bg-primary me-2">1</span> Trip Details
                                                </h6>

                                                <div className="mb-4">
                                                    <label className="form-label-crisp">Bus Type *</label>
                                                    <div className="d-flex p-1 bg-light rounded-pill border" style={{ maxWidth: '300px' }}>
                                                        <div 
                                                            id="bookingModalAcBtn"
                                                            data-bus="ac"
                                                            className={`flex-fill text-center py-2 rounded-pill fw-bold cursor-pointer transition-all ${isAcBus ? 'bg-white shadow-sm text-primary-color border' : 'text-muted'}`}
                                                            style={{ cursor: 'pointer', transition: 'all 0.3s' }}
                                                            onClick={() => setIsAcBus(true)}
                                                        >
                                                            <i className="bi bi-snow me-2"></i> AC Bus (₹300)
                                                        </div>
                                                        <div 
                                                            id="bookingModalNonAcBtn"
                                                            data-bus="non-ac"
                                                            className={`flex-fill text-center py-2 rounded-pill fw-bold cursor-pointer transition-all ${!isAcBus ? 'bg-white shadow-sm text-primary-color border' : 'text-muted'}`}
                                                            style={{ cursor: 'pointer', transition: 'all 0.3s' }}
                                                            onClick={() => setIsAcBus(false)}
                                                        >
                                                            <i className="bi bi-wind me-2"></i> Non-AC (₹250)
                                                        </div>
                                                    </div>
                                                </div>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'>
                                                        <i className='bi bi-calendar3 text-primary'></i> Date of Travel *
                                                    </label>
                                                    <input
                                                        type="date"
                                                        className="form-control form-control-lg"
                                                        {...register('travelDate')}
                                                    />
                                                    {errors.travelDate && <small className="text-danger mt-2 d-block">{errors.travelDate.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'><i className='bi bi-geo-alt text-primary'></i> Travel Point *</label>
                                                    <div className="custom-dropdown custom-dropdown-travel">
                                                        <div
                                                            className="custom-dropdown-toggle py-2 h-auto"
                                                            onClick={() => setIsTravelPointDropdownOpen(!isTravelPointDropdownOpen)}
                                                        >
                                                            {selectedTravelPoint ? (
                                                                routePickupPoints.find(r => r.id == selectedTravelPoint)?.name || 'Select Point'
                                                            ) : (
                                                                <span className="custom-dropdown-placeholder">Select Point</span>
                                                            )}
                                                        </div>
                                                        {isTravelPointDropdownOpen && (
                                                            <div className="custom-dropdown-menu">
                                                                <div
                                                                    className={`custom-dropdown-option ${!selectedTravelPoint ? 'selected' : ''}`}
                                                                    onClick={() => {
                                                                        setValue('selectedTravelPoint', '');
                                                                        setIsTravelPointDropdownOpen(false);
                                                                        trigger('selectedTravelPoint');
                                                                    }}
                                                                >
                                                                    Select Travel Point
                                                                </div>
                                                                {routePickupPoints.map((route) => (
                                                                    <div
                                                                        key={route.id}
                                                                        className={`custom-dropdown-option ${selectedTravelPoint == route.id ? 'selected' : ''}`}
                                                                        onClick={() => {
                                                                            setValue('selectedTravelPoint', route.id.toString());
                                                                            setIsTravelPointDropdownOpen(false);
                                                                            trigger('selectedTravelPoint');
                                                                        }}
                                                                    >
                                                                        {route.name}
                                                                    </div>
                                                                ))}
                                                            </div>
                                                        )}
                                                    </div>
                                                    <input type="hidden" {...register('selectedTravelPoint')} />
                                                    {errors.selectedTravelPoint && <small className="text-danger mt-2 d-block">{errors.selectedTravelPoint.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'><i className='bi bi-map text-primary'></i> Pickup Point *</label>
                                                    <div className="custom-dropdown custom-dropdown-pickup">
                                                        <div
                                                            className="custom-dropdown-toggle py-2 h-auto"
                                                            onClick={() => setIsPickupPointDropdownOpen(!isPickupPointDropdownOpen)}
                                                        >
                                                            {selectedPickupPoint ? (
                                                                pickupPointsForRoute.find(p => p.id == selectedPickupPoint)
                                                                    ? `${new Date(pickupPointsForRoute.find(p => p.id == selectedPickupPoint).time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12: true })} - ${pickupPointsForRoute.find(p => p.id == selectedPickupPoint).area}`
                                                                    : 'Select Pickup'
                                                            ) : (
                                                                <span className="custom-dropdown-placeholder">Select Pickup Point</span>
                                                            )}
                                                        </div>
                                                        {isPickupPointDropdownOpen && (
                                                            <div className="custom-dropdown-menu">
                                                                {pickupPointsForRoute && pickupPointsForRoute.length > 0 ? (
                                                                    pickupPointsForRoute.map((point) => (
                                                                        <div
                                                                            key={point.id}
                                                                            className={`custom-dropdown-option ${selectedPickupPoint == point.id ? 'selected' : ''}`}
                                                                            onClick={() => {
                                                                                setValue('selectedPickupPoint', point.id.toString());
                                                                                setIsPickupPointDropdownOpen(false);
                                                                                trigger('selectedPickupPoint');
                                                                            }}
                                                                        >
                                                                            {new Date(point.time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12: true })} - {point.area} - {point.location}
                                                                        </div>
                                                                    ))
                                                                ) : (
                                                                    <div className="custom-dropdown-option text-muted">No pickup points</div>
                                                                )}
                                                            </div>
                                                        )}
                                                    </div>
                                                    <input type="hidden" {...register('selectedPickupPoint')} />
                                                    {errors.selectedPickupPoint && <small className="text-danger mt-2 d-block">{errors.selectedPickupPoint.message}</small>}
                                                </div>
                                                <div className="mb-4">
                                                    <label className="form-label-crisp">👥 No. of Passengers *</label>
                                                    <input
                                                        type="number"
                                                        className="form-control"
                                                        placeholder="e.g. 2"
                                                        {...register('numberOfPassengers', { valueAsNumber: true })}
                                                    />
                                                    {errors.numberOfPassengers && <small className="text-danger mt-2 d-block">{errors.numberOfPassengers.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className="form-label-crisp">
                                                        <i className="bi bi-cup-hot text-primary"></i> Meals Option *
                                                    </label>
                                                    <div className="d-flex p-1 bg-light rounded-pill border" style={{ maxWidth: '300px' }}>
                                                        <div 
                                                            id="bookingModalMealYesBtn"
                                                            className={`flex-fill text-center py-2 rounded-pill fw-bold cursor-pointer transition-all ${isLunchChecked ? 'bg-white shadow-sm text-primary-color border' : 'text-muted'}`}
                                                            style={{ cursor: 'pointer', transition: 'all 0.3s' }}
                                                            onClick={() => {
                                                                setIsLunchChecked(true);
                                                                setValue('selectedLunch', '6');
                                                            }}
                                                        >
                                                            <i className={`bi bi-check-circle-fill me-1 ${isLunchChecked ? 'text-success' : 'text-muted'}`}></i> Yes (+₹200)
                                                        </div>
                                                        <div 
                                                            id="bookingModalMealNoBtn"
                                                            className={`flex-fill text-center py-2 rounded-pill fw-bold cursor-pointer transition-all ${!isLunchChecked ? 'bg-white shadow-sm text-primary-color border' : 'text-muted'}`}
                                                            style={{ cursor: 'pointer', transition: 'all 0.3s' }}
                                                            onClick={() => {
                                                                setIsLunchChecked(false);
                                                                setValue('selectedLunch', '0');
                                                            }}
                                                        >
                                                            No
                                                        </div>
                                                    </div>
                                                    
                                                    <input type="hidden" {...register('selectedLunch')} />
                                                </div>
                                            </div>

                                            {/* Section 2: Passenger & Payment Info */}
                                            <div className="col-lg-6 col-md-6 px-lg-5 px-md-4 mb-4 mb-lg-0">
                                                <h6 className="fw-bold mb-4 text-primary-color d-flex align-items-center">
                                                    <span className="badge bg-primary me-2">2</span> Passenger & Payment Info
                                                </h6>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'>Full Name *</label>
                                                    <input type="text" className="form-control" placeholder="Your full name" {...register('fullName')} />
                                                    {errors.fullName && <small className="text-danger mt-2 d-block">{errors.fullName.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'>Mobile Number *</label>
                                                    <input type="tel" className="form-control" placeholder="10-digit mobile number" {...register('mobileNumber')} />
                                                    {errors.mobileNumber && <small className="text-danger mt-2 d-block">{errors.mobileNumber.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className='form-label-crisp'>Email Address *</label>
                                                    <input type="email" className="form-control" placeholder="your@email.com" {...register('email')} />
                                                    {errors.email && <small className="text-danger mt-2 d-block">{errors.email.message}</small>}
                                                </div>

                                                <div className="mb-4">
                                                    <label className="form-label-crisp">
                                                        <i className="bi bi-credit-card text-primary"></i> Payment Method *
                                                    </label>
                                                    <div className="custom-dropdown custom-dropdown-payment">
                                                        <div 
                                                            className="custom-dropdown-toggle py-2 h-auto"
                                                            onClick={() => setIsPaymentDropdownOpen(!isPaymentDropdownOpen)}
                                                        >
                                                            <div className="d-flex align-items-center gap-2">
                                                                <i className="bi bi-shield-check text-primary"></i>
                                                                <span className="fw-bold text-dark">Paytm</span>
                                                            </div>
                                                        </div>
                                                        {isPaymentDropdownOpen && (
                                                            <div className="custom-dropdown-menu">
                                                                <div 
                                                                    className="custom-dropdown-option selected"
                                                                    onClick={() => {
                                                                        setValue('paymentGateway', 'paytm');
                                                                        setIsPaymentDropdownOpen(false);
                                                                        trigger('paymentGateway');
                                                                    }}
                                                                >
                                                                    Paytm
                                                                </div>
                                                            </div>
                                                        )}
                                                    </div>
                                                    <input type="hidden" value="paytm" {...register('paymentGateway')} />
                                                </div>

                                                {(() => {
                                                    const currentPax = numberOfPassengers && numberOfPassengers > 0 ? numberOfPassengers : 1;
                                                    const mealAddonTotal = isLunchChecked ? (200 * currentPax) : 0;
                                                    const baseBusSubtotal = isAcBus ? (300 * currentPax) : (250 * currentPax);
                                                    const subtotalPrice = totalPrice > 0 ? (totalPrice - mealAddonTotal) : baseBusSubtotal;
                                                    const displayTotal = totalPrice > 0 ? totalPrice : (subtotalPrice + mealAddonTotal);

                                                    return (
                                                        <div className="payment-summary p-4 rounded-4 mt-4 border shadow-sm" style={{ background: 'linear-gradient(145deg, #f8fbff 0%, #eef5ff 100%)', borderColor: 'rgba(9, 66, 90, 0.1)' }}>
                                                            <div className="d-flex justify-content-between align-items-center mb-1">
                                                                <span className="fw-bold text-muted">Subtotal</span>
                                                                <span className="fw-bold text-muted">₹{subtotalPrice}</span>
                                                            </div>
                                                            {isLunchChecked && (
                                                                <div className="small text-muted mb-2 d-flex flex-column gap-1">
                                                                    <div className="d-flex justify-content-between text-success">
                                                                        <span>• Meals Add-on ({currentPax > 1 ? `${currentPax} passengers` : '1 passenger'})</span>
                                                                        <span className="fw-bold">+₹{mealAddonTotal}</span>
                                                                    </div>
                                                                </div>
                                                            )}
                                                            <div className="d-flex justify-content-between align-items-center mb-3 mt-2 pt-2 border-top">
                                                                <span className="h6 mb-0 fw-bold text-dark">Total Pay</span>
                                                                <span className="h3 mb-0 fw-extrabold text-primary-color">₹{displayTotal}</span>
                                                            </div>

                                                            {formError && (
                                                                <div className="alert alert-danger py-2 px-3 small border-0 shadow-sm" role="alert">
                                                                    <i className="bi bi-exclamation-triangle-fill me-2"></i> {formError}
                                                                </div>
                                                            )}

                                                            <button
                                                                type="button"
                                                                onClick={handleCompleteBooking}
                                                                className="btn btn-primary w-100 py-3 fw-bold rounded-pill shadow-lg pulse-animation d-flex align-items-center justify-content-center gap-2"
                                                                style={{ backgroundColor: '#09425A', border: 'none' }}
                                                            >
                                                                <i className="bi bi-shield-lock-fill"></i>
                                                                Confirm & Pay Now
                                                                <i className="bi bi-arrow-right-short fs-4"></i>
                                                            </button>
                                                            <div className="text-center mt-3 small text-muted">
                                                                <i className="bi bi-lock me-1"></i> SSL Secure Gateway
                                                            </div>
                                                        </div>
                                                    );
                                                })()}
                                            </div>
                                        </div>
                                    </form>
                                )}

                                {showSummaryPage && (
                                    <div className="booking-summary mt-4">
                                        <h4 className="mb-3 text-primary-color">Booking Summary</h4>
                                        <ul className="list-group mb-4">
                                            <li className="list-group-item"><strong>Travel Route:</strong> {routePickupPoints.find(r => r.id == selectedTravelPoint)?.name || ''}</li>
                                            <li className="list-group-item"><strong>Pickup Point:</strong> {
                                                pickupPointsForRoute.find(p => p.id == selectedPickupPoint)
                                                    ? `${new Date(pickupPointsForRoute.find(p => p.id == selectedPickupPoint).time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12: true })} - ${pickupPointsForRoute.find(p => p.id == selectedPickupPoint).area} - ${pickupPointsForRoute.find(p => p.id == selectedPickupPoint).location}`
                                                    : ''
                                            }</li>
                                            <li className="list-group-item"><strong>Date of Travelling:</strong> {travelDate}</li>
                                            <li className="list-group-item"><strong>Bus Type:</strong> {isAcBus ? 'AC Bus' : 'Non-AC Bus'}</li>
                                            <li className="list-group-item"><strong>Meal Preference:</strong> {lunchOptions.find(m => m.id == selectedLunch)?.name || 'No Meal'}</li>
                                            <li className="list-group-item"><strong>Number of Passengers:</strong> {numberOfPassengers}</li>
                                            <li className="list-group-item"><strong>Total Price:</strong> ₹{totalPrice}</li>
                                        </ul>

                                        <h5 className="mb-3 text-primary-color">Contact Information</h5>
                                        <ul className="list-group mb-4">
                                            <li className="list-group-item"><strong>FullName:</strong> {savedAddress?.fullName} </li>
                                            <li className="list-group-item"><strong>Mobile:</strong> {savedAddress?.mobileNumber}</li>
                                            <li className="list-group-item"><strong>Email:</strong> {savedAddress?.email}</li>
                                        </ul>



                                        <div className="form-group mb-4">
                                            <label className='form-label-crisp'>
                                                <i className="bi bi-credit-card text-primary"></i> Payment Method
                                            </label>
                                            <div className="p-3 bg-light rounded-3 border d-flex align-items-center justify-content-between">
                                                <div className="d-flex align-items-center gap-2">
                                                    <i className="bi bi-shield-check text-success fs-5"></i>
                                                    <div>
                                                        <span className="fw-bold d-block text-dark">PhonePe</span>
                                                        <small className="text-muted">UPI, Credit/Debit Cards, NetBanking</small>
                                                    </div>
                                                </div>
                                                <span className="badge bg-success">Selected</span>
                                            </div>
                                            <input type="hidden" value="phonepe" {...register('paymentGateway')} />
                                        </div>

                                        <div className="d-flex justify-content-between">
                                            <button className="btn btn-secondary rounded-pill px-4" onClick={() => {
                                                setShowSummaryPage(false);
                                                setShowAddressForm(true);
                                            }}>
                                                Back
                                            </button>
                                            <button className="btn btn-success fw-bold rounded-pill px-5" onClick={handleCompleteBooking}>
                                                Pay Now
                                            </button>
                                        </div>
                                    </div>
                                )}
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </>
    );
};

export default App;
