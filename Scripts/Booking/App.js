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
    const [acPrice, setAcPrice] = useState(300);
    const [nonAcPrice, setNonAcPrice] = useState(250);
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
            paymentGateway: 'razorpay'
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
    const paymentGateway = watch('paymentGateway') || 'razorpay';

    const singlePrice = 50;
    const selectedBreakfastOption = breakfastOptions.find(b => b.id == selectedBreakfast);
    const breakfastPrice = selectedBreakfastOption ? selectedBreakfastOption.price : 0;


    const loadRazorpayScript = () => {
        return new Promise((resolve) => {
            if (window.Razorpay) {
                resolve(true);
                return;
            }
            const script = document.createElement('script');
            script.src = 'https://checkout.razorpay.com/v1/checkout.js';
            script.onload = () => resolve(true);
            script.onerror = () => resolve(false);
            document.body.appendChild(script);
        });
    };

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

            if (paymentGateway === 'razorpay') {
                const scriptLoaded = await loadRazorpayScript();
                if (!scriptLoaded) {
                    setFormError('Failed to load Razorpay checkout. Please check your internet connection.');
                    return;
                }

                const resp = await axios.post('/BookNow/StartRazorpayPayment', payload);
                const data = resp.data;
                if (!data || !data.razorpayOrderId || !data.razorpayKey) {
                    setFormError('Razorpay order initialization failed.');
                    return;
                }

                const options = {
                    key: data.razorpayKey,
                    amount: data.amount,
                    currency: data.currency || 'INR',
                    name: data.name || 'Krishna Mumbai Darshan',
                    description: data.description || 'Mumbai Darshan Tour Booking',
                    order_id: data.razorpayOrderId,
                    prefill: data.prefill || {
                        name: fullName,
                        email: email,
                        contact: mobileNumber
                    },
                    theme: {
                        color: '#F26522'
                    },
                    handler: async function (response) {
                        try {
                            const verifyResp = await axios.post(data.verifyUrl || '/BookNow/VerifyRazorpayPayment', {
                                orderId: data.orderId,
                                razorpay_order_id: response.razorpay_order_id,
                                razorpay_payment_id: response.razorpay_payment_id,
                                razorpay_signature: response.razorpay_signature
                            });
                            if (verifyResp.data && verifyResp.data.redirectUrl) {
                                window.location.href = verifyResp.data.redirectUrl;
                            } else {
                                window.location.href = `/BookNow/ThankYouTicket/${data.orderId}`;
                            }
                        } catch (verifyErr) {
                            setFormError(verifyErr.response?.data?.message || 'Payment verification failed. Please contact support.');
                        }
                    },
                    modal: {
                        ondismiss: function () {
                            setFormError('Payment cancelled. You can try again anytime.');
                        }
                    }
                };

                const rzp = new window.Razorpay(options);
                rzp.on('payment.failed', function (failureResponse) {
                    setFormError(failureResponse.error?.description || 'Payment failed. Please try again.');
                });
                rzp.open();
                return;
            }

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
        const selectedPt = pickupPointsForRoute.find(p => p.id == selectedPickupPoint);
        const currentAc = selectedPt && selectedPt.acPrice > 0 ? selectedPt.acPrice : acPrice;
        const currentNonAc = selectedPt && selectedPt.nonAcPrice > 0 ? selectedPt.nonAcPrice : nonAcPrice;
        if (selectedPt) {
            if (selectedPt.acPrice > 0) setAcPrice(selectedPt.acPrice);
            if (selectedPt.nonAcPrice > 0) setNonAcPrice(selectedPt.nonAcPrice);
        }

        const passengers = numberOfPassengers && numberOfPassengers > 0 ? numberOfPassengers : 1;
        const baseBusPrice = isAcBus ? currentAc : currentNonAc;
        const selectedMealObj = lunchOptions.find(m => m.id == selectedLunch);
        const currentMealPerPerson = isLunchChecked && selectedMealObj ? Number(selectedMealObj.price || 0) : 0;
        const defaultTotal = (baseBusPrice + currentMealPerPerson) * passengers;
        const activeLunchId = isLunchChecked ? (parseInt(selectedLunch, 10) || 0) : 0;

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
                            lunchId: activeLunchId
                        }
                    });
                    if (resp && resp.data && typeof resp.data.totalPrice === 'number') {
                        if (typeof resp.data.acPrice === 'number' && resp.data.acPrice > 0) setAcPrice(resp.data.acPrice);
                        if (typeof resp.data.nonAcPrice === 'number' && resp.data.nonAcPrice > 0) setNonAcPrice(resp.data.nonAcPrice);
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
    }, [isAcBus, selectedPickupPoint, numberOfPassengers, selectedTravelPoint, isLunchChecked, selectedLunch, lunchOptions, pickupPointsForRoute]);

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
                #react-booking-app .bn-main-grid {
                    display: grid;
                    grid-template-columns: minmax(0, 1.75fr) minmax(300px, 1fr);
                    gap: 22px;
                    align-items: stretch;
                }
                #react-booking-app .bn-config-card {
                    background: #ffffff;
                    border-radius: 18px;
                    box-shadow: 0 14px 40px rgba(11, 36, 71, 0.07);
                    padding: 18px 22px;
                    border: 1px solid #e6dfd3;
                    display: flex;
                    flex-direction: column;
                    justify-content: flex-start;
                    height: 100%;
                }
                #react-booking-app .bn-inclusions-strip {
                    margin-top: 12px;
                    padding: 11px 13px;
                    background: #faf7f2;
                    border: 1px solid #ebe3d5;
                    border-radius: 10px;
                }
                #react-booking-app .bn-inclusions-grid {
                    display: grid;
                    grid-template-columns: repeat(2, 1fr);
                    gap: 8px 10px;
                    margin-top: 7px;
                }
                #react-booking-app .bn-inc-item {
                    display: inline-flex;
                    align-items: center;
                    gap: 6px;
                    font-size: 11.5px !important;
                    font-weight: 600;
                    color: #0b2447 !important;
                    white-space: nowrap;
                }
                #react-booking-app .bn-inc-item i {
                    color: #f26522 !important;
                    font-size: 12.5px;
                    width: 14px;
                    text-align: center;
                    flex-shrink: 0;
                }
                #react-booking-app .bn-card-topbar {
                    display: flex;
                    flex-wrap: wrap;
                    align-items: center;
                    justify-content: space-between;
                    gap: 10px;
                    padding-bottom: 10px;
                    margin-bottom: 12px;
                    border-bottom: 1px solid #eef2f6;
                }
                #react-booking-app .bn-card-heading {
                    font-family: Georgia, "Times New Roman", serif !important;
                    font-size: 20px !important;
                    font-weight: 700 !important;
                    color: #0b2447 !important;
                    margin: 0 !important;
                    padding: 0 !important;
                    line-height: 1.2 !important;
                }
                #react-booking-app .bn-card-heading span {
                    color: #f26522 !important;
                }
                #react-booking-app .bn-step-pills {
                    display: flex;
                    flex-wrap: wrap;
                    gap: 6px;
                }
                #react-booking-app .bn-step-pill {
                    font-size: 11px !important;
                    font-weight: 600 !important;
                    color: #475569 !important;
                    background: #faf7f2;
                    border: 1px solid #e6dfd3;
                    padding: 4px 10px;
                    border-radius: 999px;
                }
                #react-booking-app .bn-step-pill.active {
                    background: #fff1e6;
                    border-color: #fdba74;
                    color: #ea580c !important;
                }
                #react-booking-app .bn-sub-heading {
                    display: flex;
                    align-items: center;
                    gap: 8px;
                    font-family: Georgia, "Times New Roman", serif !important;
                    font-size: 14.5px !important;
                    font-weight: 700 !important;
                    color: #0b2447 !important;
                    margin: 16px 0 10px !important;
                }
                #react-booking-app .bn-sub-heading:first-child {
                    margin-top: 0 !important;
                }
                #react-booking-app .bn-num-dot {
                    width: 22px;
                    height: 22px;
                    border-radius: 50%;
                    background: #0b2447;
                    color: #ffffff !important;
                    font-family: 'Outfit', sans-serif;
                    font-size: 11.5px !important;
                    font-weight: 700;
                    display: inline-flex;
                    align-items: center;
                    justify-content: center;
                }
                #react-booking-app .form-label-crisp {
                    font-size: 11px !important;
                    font-weight: 700 !important;
                    text-transform: uppercase;
                    letter-spacing: 0.6px;
                    color: #475569 !important;
                    margin-bottom: 5px !important;
                    display: flex;
                    align-items: center;
                    gap: 5px;
                }
                #react-booking-app .form-label-crisp i {
                    color: #f26522 !important;
                }
                #react-booking-app .form-control,
                #react-booking-app .custom-dropdown-toggle {
                    border-radius: 10px;
                    padding: 8px 12px;
                    font-size: 13.5px !important;
                    border: 1.5px solid #e2e8f0;
                    background: #fcfcfd;
                    color: #0f172a !important;
                    transition: all 0.2s ease;
                    min-height: 40px;
                    height: 40px;
                }
                #react-booking-app .form-control:focus,
                #react-booking-app .custom-dropdown-toggle:hover {
                    border-color: #f26522;
                    box-shadow: 0 0 0 3px rgba(242, 101, 34, 0.12);
                    background-color: #ffffff;
                }
                #react-booking-app .custom-dropdown {
                    position: relative;
                }
                #react-booking-app .custom-dropdown-toggle {
                    cursor: pointer;
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                }
                #react-booking-app .custom-dropdown-toggle::after {
                    content: "\\25BC";
                    font-size: 9px;
                    color: #64748b;
                    margin-left: 8px;
                }
                #react-booking-app .custom-dropdown-menu {
                    position: absolute;
                    z-index: 1000;
                    background: #ffffff;
                    border: 1px solid #e2e8f0;
                    border-radius: 10px;
                    width: 100%;
                    box-shadow: 0 14px 30px rgba(15, 23, 42, 0.14);
                    margin-top: 4px;
                    max-height: 220px;
                    overflow-y: auto;
                }
                #react-booking-app .custom-dropdown-option {
                    padding: 9px 12px;
                    font-size: 13px !important;
                    color: #0f172a !important;
                    cursor: pointer;
                    border-bottom: 1px solid #f1f5f9;
                }
                #react-booking-app .custom-dropdown-option:last-child { border-bottom: none; }
                #react-booking-app .custom-dropdown-option:hover { background: #fff7ed; color: #ea580c !important; }
                #react-booking-app .custom-dropdown-option.selected { background: #0b2447; color: #ffffff !important; font-weight: 600; }

                /* Pricing Tier Cards */
                #react-booking-app .bn-tier-grid {
                    display: grid;
                    grid-template-columns: repeat(2, 1fr);
                    gap: 10px;
                }
                #react-booking-app .bn-tier-card {
                    position: relative;
                    border: 1.5px solid #e2e8f0;
                    border-radius: 12px;
                    padding: 11px 13px;
                    background: #ffffff;
                    cursor: pointer;
                    transition: all 0.2s ease;
                    user-select: none;
                }
                #react-booking-app .bn-tier-card:hover {
                    border-color: #fdba74;
                }
                #react-booking-app .bn-tier-card.active {
                    border-color: #f26522;
                    background: linear-gradient(145deg, #fffaf5 0%, #fff2e6 100%);
                    box-shadow: 0 6px 18px rgba(242, 101, 34, 0.14);
                }
                #react-booking-app .bn-tier-badge {
                    position: absolute;
                    top: -8px;
                    right: 10px;
                    background: #f26522;
                    color: #ffffff !important;
                    font-size: 9px !important;
                    font-weight: 700;
                    letter-spacing: 0.8px;
                    text-transform: uppercase;
                    padding: 2px 8px;
                    border-radius: 999px;
                }
                #react-booking-app .bn-tier-top {
                    display: flex;
                    align-items: center;
                    justify-content: space-between;
                    margin-bottom: 2px;
                }
                #react-booking-app .bn-tier-name {
                    font-size: 13px !important;
                    font-weight: 700 !important;
                    color: #0b2447 !important;
                    display: flex;
                    align-items: center;
                    gap: 6px;
                }
                #react-booking-app .bn-tier-price {
                    font-family: Georgia, "Times New Roman", serif !important;
                    font-size: 16px !important;
                    font-weight: 700 !important;
                    color: #f26522 !important;
                }
                #react-booking-app .bn-tier-sub {
                    font-size: 11px !important;
                    color: #64748b !important;
                }

                /* Stepper */
                #react-booking-app .bn-pax-stepper {
                    display: flex;
                    align-items: center;
                    gap: 6px;
                }
                #react-booking-app .bn-pax-btn {
                    width: 38px;
                    height: 40px;
                    border-radius: 10px;
                    border: 1.5px solid #e2e8f0;
                    background: #faf7f2;
                    color: #0b2447 !important;
                    font-size: 16px !important;
                    font-weight: 700;
                    cursor: pointer;
                    flex-shrink: 0;
                    transition: all 0.2s;
                }
                #react-booking-app .bn-pax-btn:hover {
                    background: #0b2447;
                    border-color: #0b2447;
                    color: #ffffff !important;
                }

                /* Right Boarding Pass Ticket Summary Card */
                #react-booking-app .bn-ticket-card {
                    background: #ffffff;
                    border-radius: 18px;
                    border: 1px solid #e6dfd3;
                    box-shadow: 0 18px 44px rgba(11, 36, 71, 0.1);
                    overflow: hidden;
                    display: flex;
                    flex-direction: column;
                    height: 100%;
                }
                #react-booking-app .bn-ticket-head {
                    background: linear-gradient(135deg, #0b2447 0%, #12386b 100%);
                    padding: 13px 18px;
                    display: flex;
                    align-items: center;
                    justify-content: space-between;
                }
                #react-booking-app .bn-ticket-title {
                    font-family: Georgia, "Times New Roman", serif !important;
                    font-size: 15px !important;
                    font-weight: 700 !important;
                    color: #ffffff !important;
                    margin: 0 !important;
                    padding: 0 !important;
                    line-height: 1.2 !important;
                }
                #react-booking-app .bn-ticket-sub {
                    font-size: 11px !important;
                    color: #cbd5e1 !important;
                    display: block;
                    margin-top: 2px;
                }
                #react-booking-app .bn-ticket-pill {
                    background: #f26522;
                    color: #ffffff !important;
                    font-size: 10.5px !important;
                    font-weight: 700;
                    padding: 4px 10px;
                    border-radius: 999px;
                    text-transform: uppercase;
                }
                #react-booking-app .bn-ticket-body {
                    padding: 14px 18px;
                    background: #ffffff;
                    flex: 1;
                    display: flex;
                    flex-direction: column;
                    justify-content: flex-start;
                }
                #react-booking-app .bn-ticket-meta {
                    background: #faf7f2;
                    border: 1px solid #ebe3d5;
                    border-radius: 10px;
                    padding: 11px 14px;
                    margin-bottom: 14px;
                }
                #react-booking-app .bn-meta-row {
                    display: flex;
                    justify-content: space-between;
                    gap: 10px;
                    font-size: 12px !important;
                    padding: 4px 0;
                    border-bottom: 1px dashed #e6dfd3;
                }
                #react-booking-app .bn-meta-row:last-child { border-bottom: none; }
                #react-booking-app .bn-meta-label { color: #64748b !important; font-weight: 600; }
                #react-booking-app .bn-meta-val { color: #0b2447 !important; font-weight: 700; text-align: right; }

                #react-booking-app .bn-fare-row {
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    font-size: 13px !important;
                    color: #475569 !important;
                    margin-bottom: 8px;
                }
                #react-booking-app .bn-fare-row strong {
                    color: #0b2447 !important;
                }
                #react-booking-app .bn-fare-total {
                    display: flex;
                    justify-content: space-between;
                    align-items: center;
                    padding: 11px 0;
                    margin: 10px 0 14px;
                    border-top: 2px dashed #e2e8f0;
                    border-bottom: 2px dashed #e2e8f0;
                }
                #react-booking-app .bn-fare-total-label {
                    font-size: 14px !important;
                    font-weight: 700 !important;
                    color: #0b2447 !important;
                }
                #react-booking-app .bn-fare-total-amt {
                    font-family: Georgia, "Times New Roman", serif !important;
                    font-size: 24px !important;
                    font-weight: 700 !important;
                    color: #f26522 !important;
                }
                #react-booking-app .bn-pay-btn {
                    width: 100%;
                    padding: 11px 16px;
                    border-radius: 999px;
                    border: none;
                    background: linear-gradient(90deg, #f26522 0%, #ea580c 100%);
                    color: #ffffff !important;
                    font-size: 13.5px !important;
                    font-weight: 700 !important;
                    display: inline-flex;
                    align-items: center;
                    justify-content: center;
                    gap: 8px;
                    box-shadow: 0 10px 22px rgba(242, 101, 34, 0.34);
                    transition: all 0.25s ease;
                    cursor: pointer;
                }
                #react-booking-app .bn-pay-btn:hover {
                    transform: translateY(-2px);
                    box-shadow: 0 14px 28px rgba(242, 101, 34, 0.48);
                }
                #react-booking-app .bn-trust-mini {
                    display: flex;
                    justify-content: center;
                    gap: 14px;
                    margin-top: 6px;
                    margin-bottom: 0;
                    font-size: 11px !important;
                    color: #64748b !important;
                    font-weight: 600;
                }
                #react-booking-app .bn-trust-mini i {
                    color: #16a34a !important;
                }

                @media (max-width: 991.98px) {
                    #react-booking-app .bn-main-grid {
                        grid-template-columns: 1fr;
                    }
                    #react-booking-app .bn-ticket-card {
                        position: static;
                    }
                }
                @media (max-width: 575.98px) {
                    #react-booking-app .bn-config-card {
                        padding: 16px 14px;
                    }
                    #react-booking-app .bn-tier-grid {
                        grid-template-columns: 1fr;
                    }
                }
            `}</style>
            <div id="react-booking-app" className="booking-wrapper" style={{ width: "100%" }}>
                {showBookingForm && (() => {
                    const currentPax = numberOfPassengers && numberOfPassengers > 0 ? numberOfPassengers : 1;
                    const seatRate = isAcBus ? acPrice : nonAcPrice;
                    const selectedMealObj = lunchOptions.find(m => m.id == selectedLunch);
                    const mealUnitRate = isLunchChecked && selectedMealObj ? Number(selectedMealObj.price || 0) : 0;
                    const mealAddonTotal = mealUnitRate * currentPax;
                    const baseBusSubtotal = seatRate * currentPax;
                    const subtotalPrice = totalPrice > 0 ? (totalPrice - mealAddonTotal) : baseBusSubtotal;
                    const displayTotal = totalPrice > 0 ? totalPrice : (subtotalPrice + mealAddonTotal);
                    const selectedRouteObj = routePickupPoints.find(r => r.id == selectedTravelPoint);
                    const selectedPointObj = pickupPointsForRoute.find(p => p.id == selectedPickupPoint);

                    return (
                        <form onSubmit={handleBookingSubmit} className="form-horizontal">
                            <div className="bn-main-grid">
                                {/* LEFT: Configurator Card */}
                                <div className="bn-config-card">
                                    <div className="bn-card-topbar">
                                        <h5 className="bn-card-heading">
                                            Book Your <span>Darshan Pass</span>
                                        </h5>
                                        <div className="bn-step-pills">
                                            <span className="bn-step-pill active">1. Coach &amp; Route</span>
                                            <span className="bn-step-pill active">2. Traveller</span>
                                            <span className="bn-step-pill">3. Instant Ticket</span>
                                        </div>
                                    </div>

                                    <div className="bn-sub-heading">
                                        <span className="bn-num-dot">1</span> Choose Coach Tier &amp; Travel Schedule
                                    </div>

                                    <div className="bn-tier-grid mb-3">
                                        <div
                                            id="bookingModalAcBtn"
                                            data-bus="ac"
                                            className={`bn-tier-card ${isAcBus ? 'active' : ''}`}
                                            onClick={() => setIsAcBus(true)}
                                        >
                                            <span className="bn-tier-badge">Popular</span>
                                            <div className="bn-tier-top">
                                                <span className="bn-tier-name"><i className="bi bi-snow text-primary"></i> AC Luxury Coach</span>
                                                <span className="bn-tier-price">₹{acPrice}</span>
                                            </div>
                                            <div className="bn-tier-sub">Air-conditioned pushback seats &amp; guide</div>
                                        </div>
                                        <div
                                            id="bookingModalNonAcBtn"
                                            data-bus="non-ac"
                                            className={`bn-tier-card ${!isAcBus ? 'active' : ''}`}
                                            onClick={() => setIsAcBus(false)}
                                        >
                                            <div className="bn-tier-top">
                                                <span className="bn-tier-name"><i className="bi bi-wind text-secondary"></i> Non-AC Classic</span>
                                                <span className="bn-tier-price">₹{nonAcPrice}</span>
                                            </div>
                                            <div className="bn-tier-sub">Breezy classic coach with sightseeing</div>
                                        </div>
                                    </div>

                                    <div className="row g-2 mb-3">
                                        <div className="col-md-4 col-sm-6">
                                            <label className='form-label-crisp'><i className='bi bi-calendar3'></i> Travel Date *</label>
                                            <input type="date" className="form-control" {...register('travelDate')} />
                                            {errors.travelDate && <small className="text-danger mt-1 d-block">{errors.travelDate.message}</small>}
                                        </div>
                                        <div className="col-md-4 col-sm-6">
                                            <label className="form-label-crisp"><i className="bi bi-people"></i> Passengers *</label>
                                            <div className="bn-pax-stepper">
                                                <button
                                                    type="button"
                                                    className="bn-pax-btn"
                                                    onClick={() => {
                                                        const next = Math.max(1, (parseInt(numberOfPassengers, 10) || 1) - 1);
                                                        setValue('numberOfPassengers', next, { shouldValidate: true });
                                                    }}
                                                >-</button>
                                                <input
                                                    type="number"
                                                    className="form-control text-center fw-bold"
                                                    min="1"
                                                    max="50"
                                                    {...register('numberOfPassengers', { valueAsNumber: true })}
                                                />
                                                <button
                                                    type="button"
                                                    className="bn-pax-btn"
                                                    onClick={() => {
                                                        const next = Math.min(50, (parseInt(numberOfPassengers, 10) || 1) + 1);
                                                        setValue('numberOfPassengers', next, { shouldValidate: true });
                                                    }}
                                                >+</button>
                                            </div>
                                            {errors.numberOfPassengers && <small className="text-danger mt-1 d-block">{errors.numberOfPassengers.message}</small>}
                                        </div>
                                        <div className="col-md-4">
                                            <label className="form-label-crisp"><i className="bi bi-credit-card"></i> Payment *</label>
                                            <div className="custom-dropdown custom-dropdown-payment">
                                                <div className="custom-dropdown-toggle" onClick={() => setIsPaymentDropdownOpen(!isPaymentDropdownOpen)}>
                                                    <span className="fw-semibold">
                                                        {paymentGateway === 'paytm' ? 'Paytm (UPI / Card)' : 'Razorpay (UPI / Card)'}
                                                    </span>
                                                </div>
                                                {isPaymentDropdownOpen && (
                                                    <div className="custom-dropdown-menu">
                                                        <div
                                                            className={`custom-dropdown-option ${paymentGateway === 'razorpay' ? 'selected' : ''}`}
                                                            onClick={() => {
                                                                setValue('paymentGateway', 'razorpay');
                                                                setIsPaymentDropdownOpen(false);
                                                                trigger('paymentGateway');
                                                            }}
                                                        >
                                                            Razorpay (UPI / Cards / NetBanking)
                                                        </div>
                                                        <div
                                                            className={`custom-dropdown-option ${paymentGateway === 'paytm' ? 'selected' : ''}`}
                                                            onClick={() => {
                                                                setValue('paymentGateway', 'paytm');
                                                                setIsPaymentDropdownOpen(false);
                                                                trigger('paymentGateway');
                                                            }}
                                                        >
                                                            Paytm (UPI / Cards / NetBanking)
                                                        </div>
                                                    </div>
                                                )}
                                            </div>
                                            <input type="hidden" {...register('paymentGateway')} />
                                        </div>
                                    </div>

                                    <div className="row g-2 mb-3">
                                        <div className="col-md-6">
                                            <label className='form-label-crisp'><i className='bi bi-geo-alt'></i> Travel Route *</label>
                                            <div className="custom-dropdown custom-dropdown-travel">
                                                <div className="custom-dropdown-toggle" onClick={() => setIsTravelPointDropdownOpen(!isTravelPointDropdownOpen)}>
                                                    {selectedRouteObj ? selectedRouteObj.name : <span className="text-muted">Select Travel Route</span>}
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
                                                            Select Travel Route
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
                                            {errors.selectedTravelPoint && <small className="text-danger mt-1 d-block">{errors.selectedTravelPoint.message}</small>}
                                        </div>

                                        <div className="col-md-6">
                                            <label className='form-label-crisp'><i className='bi bi-pin-map'></i> Boarding Pickup Point *</label>
                                            <div className="custom-dropdown custom-dropdown-pickup">
                                                <div className="custom-dropdown-toggle" onClick={() => setIsPickupPointDropdownOpen(!isPickupPointDropdownOpen)}>
                                                    {selectedPointObj
                                                        ? `${new Date(selectedPointObj.time).toLocaleTimeString([], { hour: '2-digit', minute: '2-digit', hour12: true })} - ${selectedPointObj.area}`
                                                        : <span className="text-muted">Select Pickup Point</span>}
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
                                                            <div className="custom-dropdown-option text-muted">Please select a travel route first</div>
                                                        )}
                                                    </div>
                                                )}
                                            </div>
                                            <input type="hidden" {...register('selectedPickupPoint')} />
                                            {errors.selectedPickupPoint && <small className="text-danger mt-1 d-block">{errors.selectedPickupPoint.message}</small>}
                                        </div>
                                    </div>

                                    <div className="mb-3">
                                        <label className="form-label-crisp"><i className="bi bi-cup-hot"></i> Meals Add-On Option</label>
                                        <div className="bn-tier-grid">
                                            {lunchOptions.filter(m => Number(m.price || 0) > 0).map((meal) => {
                                                const isMealSelected = isLunchChecked && selectedLunch == meal.id.toString();
                                                return (
                                                    <div
                                                        key={meal.id}
                                                        className={`bn-tier-card ${isMealSelected ? 'active' : ''}`}
                                                        onClick={() => {
                                                            setIsLunchChecked(true);
                                                            setValue('selectedLunch', meal.id.toString());
                                                        }}
                                                    >
                                                        <div className="bn-tier-top">
                                                            <span className="bn-tier-name"><i className="bi bi-check-circle-fill text-success"></i> {meal.name}</span>
                                                            <span className="bn-tier-price">+₹{meal.price}</span>
                                                        </div>
                                                        <div className="bn-tier-sub">Per passenger meal add-on</div>
                                                    </div>
                                                );
                                            })}
                                            <div
                                                id="bookingModalMealNoBtn"
                                                className={`bn-tier-card ${!isLunchChecked ? 'active' : ''}`}
                                                onClick={() => {
                                                    setIsLunchChecked(false);
                                                    setValue('selectedLunch', '0');
                                                }}
                                            >
                                                <div className="bn-tier-top">
                                                    <span className="bn-tier-name">Tour Only</span>
                                                    <span className="bn-tier-price">₹0</span>
                                                </div>
                                                <div className="bn-tier-sub">Sightseeing seat without meals</div>
                                            </div>
                                        </div>
                                        <input type="hidden" {...register('selectedLunch')} />
                                    </div>

                                    <div className="bn-sub-heading">
                                        <span className="bn-num-dot">2</span> Traveller Contact Details
                                    </div>

                                    <div className="row g-2">
                                        <div className="col-md-4">
                                            <label className='form-label-crisp'><i className="bi bi-person"></i> Full Name *</label>
                                            <input type="text" className="form-control" placeholder="Passenger full name" {...register('fullName')} />
                                            {errors.fullName && <small className="text-danger mt-1 d-block">{errors.fullName.message}</small>}
                                        </div>
                                        <div className="col-md-4">
                                            <label className='form-label-crisp'><i className="bi bi-phone"></i> Mobile *</label>
                                            <input type="tel" className="form-control" placeholder="10-digit mobile" {...register('mobileNumber')} />
                                            {errors.mobileNumber && <small className="text-danger mt-1 d-block">{errors.mobileNumber.message}</small>}
                                        </div>
                                        <div className="col-md-4">
                                            <label className='form-label-crisp'><i className="bi bi-envelope"></i> Email *</label>
                                            <input type="email" className="form-control" placeholder="your@email.com" {...register('email')} />
                                            {errors.email && <small className="text-danger mt-1 d-block">{errors.email.message}</small>}
                                        </div>
                                    </div>
                                </div>

                                {/* RIGHT: Sticky Boarding Pass & Fare Card */}
                                <div className="bn-ticket-card">
                                    <div className="bn-ticket-head">
                                        <div>
                                            <h6 className="bn-ticket-title">Mumbai Darshan Pass</h6>
                                            <span className="bn-ticket-sub">Live Ticket &amp; Fare Summary</span>
                                        </div>
                                        <span className="bn-ticket-pill">{isAcBus ? 'AC Coach' : 'Non-AC'}</span>
                                    </div>
                                    <div className="bn-ticket-body">
                                        <div className="bn-ticket-meta">
                                            <div className="bn-meta-row">
                                                <span className="bn-meta-label">Travel Date</span>
                                                <span className="bn-meta-val">{travelDate || 'Not selected'}</span>
                                            </div>
                                            <div className="bn-meta-row">
                                                <span className="bn-meta-label">Route</span>
                                                <span className="bn-meta-val">{selectedRouteObj ? selectedRouteObj.name : 'Not selected'}</span>
                                            </div>
                                            <div className="bn-meta-row">
                                                <span className="bn-meta-label">Pickup</span>
                                                <span className="bn-meta-val">{selectedPointObj ? selectedPointObj.area : 'Not selected'}</span>
                                            </div>
                                            <div className="bn-meta-row">
                                                <span className="bn-meta-label">Seats</span>
                                                <span className="bn-meta-val">{currentPax} {currentPax > 1 ? 'Passengers' : 'Passenger'}</span>
                                            </div>
                                        </div>

                                        <div className="bn-fare-row">
                                            <span>{isAcBus ? 'AC Coach' : 'Non-AC Coach'} ({currentPax} × ₹{seatRate})</span>
                                            <strong>₹{subtotalPrice}</strong>
                                        </div>
                                        {isLunchChecked && mealUnitRate > 0 && (
                                            <div className="bn-fare-row">
                                                <span>{selectedMealObj?.name || 'Meals Add-on'} ({currentPax} × ₹{mealUnitRate})</span>
                                                <strong className="text-success">+₹{mealAddonTotal}</strong>
                                            </div>
                                        )}
                                        <div className="bn-fare-row">
                                            <span>Booking &amp; E-Ticket Fee</span>
                                            <span className="badge bg-success">FREE</span>
                                        </div>

                                        <div className="bn-fare-total">
                                            <span className="bn-fare-total-label">Total Payable</span>
                                            <span className="bn-fare-total-amt">₹{displayTotal}</span>
                                        </div>

                                        {formError && (
                                            <div className="alert alert-danger py-2 px-3 small border-0 shadow-sm mb-3" role="alert">
                                                <i className="bi bi-exclamation-triangle-fill me-2"></i> {formError}
                                            </div>
                                        )}

                                        <button type="button" onClick={handleCompleteBooking} className="bn-pay-btn">
                                            <i className="fas fa-lock"></i>
                                            Confirm &amp; Pay ₹{displayTotal}
                                            <i className="fas fa-arrow-right"></i>
                                        </button>

                                        <div className="bn-trust-mini">
                                            <span><i className="fas fa-check-circle me-1"></i> Instant Ticket</span>
                                            <span><i className="fas fa-shield-alt me-1"></i> SSL Encrypted</span>
                                        </div>

                                        <div className="bn-inclusions-strip">
                                            <div style={{ fontSize: '10px', fontWeight: '700', letterSpacing: '0.8px', textTransform: 'uppercase', color: '#ea580c' }}>
                                                Included In Your Pass
                                            </div>
                                            <div className="bn-inclusions-grid">
                                                <span className="bn-inc-item"><i className="fas fa-user-tie"></i> Tour Guide</span>
                                                <span className="bn-inc-item"><i className="fas fa-map-marked-alt"></i> 20+ Stops</span>
                                                <span className="bn-inc-item"><i className="fab fa-whatsapp"></i> WhatsApp Pass</span>
                                                <span className="bn-inc-item"><i className="fas fa-clock"></i> 15m Early Check-in</span>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </form>
                    );
                })()}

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
        </>
    );
};

export default App;
