import React, { useState, useContext, createContext, useEffect, useCallback } from 'react';

const API_BASE_URL = 'https://localhost:44309/api';


const initialCheckInState = {
    entranceId: '',
    visitorName: '',
    visitorEmail: '',
    companyName: '',
    teamCode: '',
    acceptedRules: false,
};

// --- 2. Context API (State Management) ---

const CheckInContext = createContext(null);

const CheckInProvider = ({ children }) => {
    const [visitorData, setVisitorData] = useState(initialCheckInState);
    const [currentStep, setCurrentStep] = useState(1);
    const [apiStatus, setApiStatus] = useState({ loading: false, error: null, successId: null, checkInTimeUtc: null });
    const [teams, setTeams] = useState([]);

    
    const nextStep = () => setCurrentStep(prev => Math.min(prev + 1, 5));
    
    const prevStep = () => setCurrentStep(prev => Math.max(prev - 1, 1));
   
    const updateData = (updates) => setVisitorData(prev => ({ ...prev, ...updates }));
    
    const resetFlow = () => {
        setVisitorData(initialCheckInState);
        setCurrentStep(1);
        setApiStatus({ loading: false, error: null, successId: null, timestamp: null });
    };

    // API:(Endpoint: /api/teams)
    const fetchTeams = useCallback(async () => {
        setApiStatus(prev => ({ ...prev, loading: true, error: null }));
        try {
            const response = await fetch(`${API_BASE_URL}/team/all`);
            if (!response.ok) {
                throw new Error('Error');
            }
            const data = await response.json();
            setTeams(data);
        } catch (error) {
            console.error("Unloaded:", error);
            setApiStatus(prev => ({ ...prev, error: 'Please check console' }));
        } finally {
            setApiStatus(prev => ({ ...prev, loading: false }));
        }
    }, []);

    // API: (Endpoint: /api/visitorentry/checkin)
    const performCheckIn = useCallback(async () => {
        setApiStatus(prev => ({ ...prev, loading: true, error: null }));
        console.log("visitorData2" + visitorData);
        
        const payload = {
            entranceId: visitorData.entranceId,
            visitorName: visitorData.name,
            visitorEmail: visitorData.email,
            companyName: visitorData.companyName,
            teamCode: visitorData.teamId,
            acceptedRules: true
        };

        try {
            const response = await fetch(`${API_BASE_URL}/visitorentry/checkin`, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload),
            });

            if (!response.ok) {
                const errorDetail = await response.json();
                const errorMessage = errorDetail?.errors
                    ? Object.values(errorDetail.errors).flat().join(' ')
                    : 'Error';
                throw new Error(errorMessage);
            }

            const successData = await response.json();

            setApiStatus({
                loading: false,
                error: null,
                successId: successData.id,
                timestamp: successData.checkInTimeUtc,
            });

            nextStep(); // 

        } catch (error) {
            
            console.error("Check-In Error:", error);
            setApiStatus({
                loading: false,
                error: error.message || 'Error !',
                successId: null,
                timestamp: null
            });
        }
    }, [visitorData, nextStep]);

    return (
        <CheckInContext.Provider value={{
            visitorData,
            currentStep,
            apiStatus,
            teams,
            nextStep,
            prevStep,
            updateData,
            resetFlow,
            fetchTeams,
            performCheckIn,
        }}>
            {children}
        </CheckInContext.Provider>
    );
};

// Context Hook'u
const useCheckIn = () => useContext(CheckInContext);

// General

const FormContainer = ({ title, children, onBack, isFinal }) => {
    const { currentStep } = useCheckIn();
    return (
       
        <div className="flex flex-col h-screen bg-gray-50 p-4 sm:p-8 justify-center items-center">
            <div className="w-full max-w-5xl">
                <header className="flex justify-between items-center pb-4 mb-6 border-b border-gray-200">
                    <h1 className="text-2xl font-extrabold text-indigo-700">
                        {title}
                    </h1>
                    <span className="text-sm font-medium text-gray-500">
                        Step {isFinal ? '5' : currentStep}/5
                    </span>
                </header>
                <main className="flex-grow">
                    <div className="bg-white p-6 rounded-xl shadow-lg border border-gray-100">
                        {children}
                    </div>
                </main>
                <footer className="mt-8 pt-4">
                    {onBack && (
                        <button
                            onClick={onBack}
                            className="w-full py-3 px-4 bg-gray-100 text-gray-700 font-semibold rounded-lg hover:bg-gray-200 transition duration-150 shadow-sm"
                        >
                            &larr; Back
                        </button>
                    )}
                </footer>
            </div>
        </div>
    );
};

const ReviewItem = ({ label, value, className = 'text-gray-700' }) => (
    <div className="flex justify-between items-start p-2 border-b border-gray-100 last:border-b-0">
        <span className="font-medium text-gray-500">{label}:</span>
        <span className={`text-right font-semibold ${className}`}>{value}</span>
    </div>
);

const SummaryItem = ({ label, value }) => (
    <div className="flex justify-between items-start">
        <span className="font-medium text-gray-500">{label}:</span>
        <span className="font-semibold text-gray-800">{value}</span>
    </div>
);

// --- 4. Screens (Steps) ---

// --- Step 1: Entrance ---
const EntranceScreen = () => {
    const { visitorData, updateData, nextStep } = useCheckIn();
    const [entranceId, setEntranceId] = useState(visitorData.entranceId);
    const [error, setError] = useState('');

    const handleSubmit = (e) => {
        e.preventDefault();
        setError('');

        if (!entranceId.trim() || entranceId.trim().length < 10) {
            // Business Rule: Entrance ID must be present and reasonably long (min 10)
            setError('Login ID is required and must be at least 10 characters.');
            return;
        }

        updateData({ entranceId: entranceId.trim() });
        nextStep();
    };

    return (
        <FormContainer title="1/5 Enrance ID">
            <p className="mb-4 text-sm text-gray-500">
                Please Enter your (Entrance ID).
            </p>
            <form onSubmit={handleSubmit}>
                <div className="mb-4">
                    <label htmlFor="entranceId" className="block text-sm font-medium text-gray-700 mb-1">
                        EntranceID (GUID)
                    </label>
                    <input
                        id="entranceId"
                        type="text"
                        value={entranceId}
                        onChange={(e) => setEntranceId(e.target.value)}
                        className="w-full p-3 border border-gray-300 rounded-lg focus:ring-indigo-500 focus:border-indigo-500 transition"
                        placeholder="XXXX-YYYY-ZZZZ-GUID"
                        required
                        maxLength={11} // GUID length
                    />
                </div>
                {error && <p className="text-red-500 text-sm mb-4 font-medium bg-red-50 p-2 rounded-lg border border-red-300">{error}</p>}
                <button
                    type="submit"
                    className="w-full py-3 bg-indigo-600 text-white font-semibold rounded-lg shadow-md hover:bg-indigo-700 transition duration-150 focus:outline-none focus:ring-4 focus:ring-indigo-500 focus:ring-opacity-50"
                >
                    Next
                </button>
            </form>
        </FormContainer>
    );
};

// --- Step 2: Personal Info ---
const PersonalScreen = () => {
    const { visitorData, updateData, nextStep, prevStep } = useCheckIn();
    const [formData, setFormData] = useState({
        name: visitorData.name,
        email: visitorData.email,
        companyName: visitorData.companyName
    });
    const [errors, setErrors] = useState({});

    const validate = () => {
        let newErrors = {};
        if (!formData.name.trim()) newErrors.name = 'Name Surname required';
        // Basit email regex kontrolü
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(formData.email)) newErrors.email = 'Please valid e-mail address.';
        if (!formData.companyName.trim()) newErrors.companyName = 'Company name required.';
        setErrors(newErrors);
        return Object.keys(newErrors).length === 0;
    };

    const handleChange = (e) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
        if (errors[e.target.name]) {
            setErrors(prev => ({ ...prev, [e.target.name]: null }));
        }
    };

    const handleSubmit = (e) => {
        e.preventDefault();
        if (validate()) {
            updateData(formData);
            nextStep();
        }
    };

    const InputField = ({ id,name, label, type = 'text', placeholder, error }) => (
        <div>
            <label htmlFor={name} className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
            <input
                name={name}
                id={id}
                type={type}
                value={formData[name]}
                onChange={handleChange}
                className={`w-full p-3 border ${error ? 'border-red-500' : 'border-gray-300'} rounded-lg focus:ring-indigo-500 focus:border-indigo-500 transition`}
                placeholder={placeholder}
                required
            />
            {error && <p className="text-red-500 text-xs mt-1 font-medium">{error}</p>}
        </div>
    );

    return (
        <FormContainer title="2/5 Personal Info" onBack={prevStep}>
            <form onSubmit={handleSubmit}>
                <div className="space-y-4">
                    <InputField
                        id ="name"
                        name="name"
                        label="Name Surname"
                        placeholder="Fullname"
                        error={errors.name}
                    />
                    <InputField
                        id ="email"
                        name="email"
                        label="E-Mail"
                        type="email"
                        placeholder="sample@sirket.com"
                        error={errors.email}
                    />
                    <InputField
                        id="companyName"
                        name="companyName"
                        label="Company Name"
                        placeholder="Company Name"
                        error={errors.companyName}
                    />
                </div>
                <button
                    type="submit"
                    className="w-full py-3 mt-6 bg-indigo-600 text-white font-semibold rounded-lg shadow-md hover:bg-indigo-700 transition duration-150 focus:outline-none focus:ring-4 focus:ring-indigo-500 focus:ring-opacity-50"
                >
                    Next
                </button>
            </form>
        </FormContainer>
    );
};

// --- Step 3: Team amd Rules---
const TeamRulesScreen = () => {
    const { visitorData, updateData, nextStep, prevStep, teams, fetchTeams, apiStatus } = useCheckIn();
    const [selectedTeamId, setSelectedTeamId] = useState(visitorData.teamId || '');
    const [acceptedRules, setAcceptedRules] = useState(visitorData.acceptedRules);
    const [error, setError] = useState('');

    useEffect(() => {
        if (teams.length === 0 && !apiStatus.loading) {
            fetchTeams();
        }
    }, [teams.length, fetchTeams, apiStatus.loading]);

    const handleSubmit = (e) => {
        e.preventDefault();
        setError('');

        if (!selectedTeamId) {
            setError('Please Select Team');
            return;
        }
        // Business Rule: Rules checkbox must be accepted
        if (!acceptedRules) {
            setError('Check Rule and Policies');
            return;
        }

        const selectedTeam = teams.find(t => t.code === selectedTeamId);

        updateData({
            teamId: selectedTeamId,
            acceptedRules,
            teamName: selectedTeam ? selectedTeam.description : 'Unknown' //
        });
        nextStep();
    };

    const handleTeamChange = (e) => {
        setSelectedTeamId(e.target.value);
        if (error) setError('');
    }

    return (
        <FormContainer title="3/5 Team and Rules" onBack={prevStep}>
            <form onSubmit={handleSubmit}>
                <div className="space-y-6">
                    <section>
                        <h3 className="text-lg font-bold text-gray-800 mb-3">Teams</h3>
                        {apiStatus.loading && <p className="text-indigo-600 flex items-center"><span className="animate-spin mr-2">⚙️</span> Teams Loading...</p>}
                        {apiStatus.error && <p className="text-red-500 font-medium">⚠️ {apiStatus.error}</p>}

                        <select
                            value={selectedTeamId}
                            onChange={handleTeamChange}
                            className="w-full p-3 border border-gray-300 rounded-lg focus:ring-indigo-500 focus:border-indigo-500 transition"
                            required
                            disabled={apiStatus.loading || teams.length === 0}
                        >
                            <option value="">-- Select a Team --</option>
                            {teams.map((team) => (
                                // API'dan gelen team.id ve team.name kullanılır
                                <option key={team.code} value={team.code}>
                                    {team.description}
                                </option>
                            ))}
                        </select>
                    </section>

                    <section className="pt-4 border-t border-gray-100">
                        <h3 className="text-lg font-bold text-gray-800 mb-3">Rules</h3>
                        <div className="bg-gray-50 p-4 rounded-lg border border-gray-200 text-sm">
                            <p className="text-gray-700">
                                You must accept our security and privacy policies.
                                <a href="#" onClick={(e) => e.preventDefault()} className="text-indigo-600 hover:underline ml-1 font-medium">More Information</a>.
                            </p>
                        </div>
                        <div className="mt-4 flex items-center">
                            <input
                                id="acceptedRules"
                                type="checkbox"
                                checked={acceptedRules}
                                onChange={(e) => { setAcceptedRules(e.target.checked); if (error) setError(''); }}
                                className="h-5 w-5 text-indigo-600 border-gray-300 rounded focus:ring-indigo-500"
                            />
                            <label htmlFor="acceptedRules" className="ml-3 text-base text-gray-700 select-none">
                                I have read and accept rules.
                            </label>
                        </div>
                    </section>
                </div>

                {error && <p className="text-red-500 text-sm mt-4 font-medium bg-red-50 p-2 rounded-lg border border-red-300">{error}</p>}

                <button
                    type="submit"
                    disabled={!selectedTeamId || !acceptedRules || apiStatus.loading}
                    className={`w-full py-3 mt-6 font-semibold rounded-lg shadow-md transition duration-150 
            ${(selectedTeamId && acceptedRules && !apiStatus.loading) ? 'bg-indigo-600 text-white hover:bg-indigo-700' : 'bg-gray-300 text-gray-500 cursor-not-allowed'}`
                    }
                >
                    Next
                </button>
            </form>
        </FormContainer>
    );
};

// --- Step 4:Check-In ---
const ReviewScreen = () => {
    const { visitorData, prevStep, performCheckIn, apiStatus } = useCheckIn();
    console.log(visitorData);
    const handleCheckIn = () => {
        performCheckIn();
    };

    const isLoading = apiStatus.loading;

    return (
        <FormContainer title="4/5 Review and Record" onBack={prevStep}>
            <h3 className="text-lg font-bold text-gray-800 mb-4 border-b pb-2">Check Your Info</h3>

            <div className="space-y-3 font-sans text-sm">
                <ReviewItem label="Entrance ID" value={visitorData.entranceId} />
                <ReviewItem label="Name Surname" value={visitorData.name} />
                <ReviewItem label="E-Mail" value={visitorData.email} />
                <ReviewItem label="Company Name" value={visitorData.companyName} />
                <ReviewItem label="Visited Team" value={visitorData.teamName || 'Not Selected'} />
                <ReviewItem label="Rules Approvement" value={visitorData.acceptedRules ? 'Yes' : 'No'}
                    className={visitorData.acceptedRules ? 'text-green-600' : 'text-red-500'} />
            </div>

            {apiStatus.error && (
                <div className="mt-4 p-3 bg-red-100 border border-red-400 text-red-700 rounded-lg text-sm font-medium">
                    Hata: {apiStatus.error}
                </div>
            )}

            <button
                onClick={handleCheckIn}
                disabled={isLoading}
                className={`w-full py-3 mt-6 font-semibold rounded-lg shadow-xl transition duration-150 
          ${isLoading ? 'bg-indigo-400 cursor-wait' : 'bg-indigo-600 hover:bg-indigo-700'} text-white focus:outline-none focus:ring-4 focus:ring-indigo-500 focus:ring-opacity-50`
                }
            >
                {isLoading ? (
                    <div className="flex items-center justify-center">
                        {/* Loading Spinner SVG */}
                        <svg className="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                            <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                            <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                        </svg>
                        Saving...
                    </div>
                ) : 'CHECK-IN'}
            </button>
        </FormContainer>
    );
};


// --- Step 5: Summary ---
const SuccessScreen = () => {
    const { visitorData, apiStatus, resetFlow } = useCheckIn();

    // not sucess api result 
    if (!apiStatus.successId) {
        return (
            <FormContainer title="Hata" isFinal={true}>
                <p className="text-red-600">Please try again</p>
                <button onClick={resetFlow} className="w-full py-3 mt-6 bg-indigo-600 text-white font-semibold rounded-lg">
                    Start Again
                </button>
            </FormContainer>
        );
    }

    const localTimestamp =  apiStatus.timestamp ? new Date(apiStatus.timestamp).toLocaleString('tr-TR', {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit',
        second: '2-digit'
    }) : 'Unknown';

    return (
        <div className="flex flex-col h-screen bg-gray-50 p-4 sm:p-8 justify-center items-center text-center">
            <div className="bg-white p-8 rounded-2xl shadow-2xl w-full max-w-md">
                <div className="mb-6">
                    {/* Success SVG */}
                    <svg className="mx-auto h-16 w-16 text-green-500" fill="none" stroke="currentColor" viewBox="0 0 24 24" xmlns="http://www.w3.org/2000/svg">
                        <path strokeLinecap="round" strokeLinejoin="round" strokeWidth="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"></path>
                    </svg>
                </div>

                <h1 className="text-3xl font-extrabold text-green-600 mb-3">Check-In Successful!</h1>

                <p className="text-gray-600 mb-6">
                    Dear <span className="font-semibold">{visitorData.name}</span>, your registration has been completed successfully..
                </p>

                <div className="space-y-3 text-sm p-4 bg-green-50 rounded-lg border border-green-200">
                    <SummaryItem label="Record Number" value={apiStatus.successId} />
                    <SummaryItem label="Entrance ID" value={visitorData.entranceId} />
                    <SummaryItem label="Visted Team" value={visitorData.teamName} />
                    <SummaryItem label="Entrance Time (Local)" value={localTimestamp} />

                </div>

                <button
                    onClick={resetFlow}
                    className="w-full py-3 mt-8 bg-indigo-600 text-white font-semibold rounded-lg shadow-md hover:bg-indigo-700 transition duration-150 focus:outline-none focus:ring-4 focus:ring-indigo-500 focus:ring-opacity-50"
                >
                    New Checkin
                </button>
            </div>
        </div>
    );
};

// Component
const StepRenderer = () => {
    const { currentStep } = useCheckIn();

    switch (currentStep) {
        case 1:
            return <EntranceScreen />;
        case 2:
            return <PersonalScreen />;
        case 3:
            return <TeamRulesScreen />;
        case 4:
            return <ReviewScreen />;
        case 5:
            return <SuccessScreen />;
        default:
            return <EntranceScreen />; 
    }
};


export default function App() {
    const [tailwindLoaded, setTailwindLoaded] = useState(false);

    // Tailwind load CSS'i 
    useEffect(() => {
        const script = document.createElement('script');
        script.src = 'https://cdn.tailwindcss.com';
        script.onload = () => {
            setTailwindLoaded(true);
            // load font
            const link = document.createElement('link');
            link.href = "https://fonts.googleapis.com/css2?family=Inter:wght@100..900&display=swap";
            link.rel = "stylesheet";
            document.head.appendChild(link);
        };
        document.head.appendChild(script);
    }, []);

    if (!tailwindLoaded) {
        return <div className="flex justify-center items-center h-screen bg-gray-50 text-xl font-bold text-indigo-600">Loading...</div>;
    }

    return (
        // 
        <CheckInProvider>
            <div className="font-sans antialiased text-gray-900 h-screen" style={{ fontFamily: 'Inter, sans-serif' }}>
                <StepRenderer />
            </div>
        </CheckInProvider>
    );
}