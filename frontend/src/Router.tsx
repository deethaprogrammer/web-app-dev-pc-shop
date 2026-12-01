import { Routes, Route } from 'react-router-dom';

import Home from '#pages/Home';
import Create from '#pages/Create';
import Prebuilts from '#pages/Prebuilt';
import Community from '#pages/Community';
import UserProfile from '#pages/UserProfile';
import MyBuilds from '#pages/MyBuilds';
import Login from '#pages/Login';
import CommPc from '#pages/CommPc';
import CommStick from '#pages/CommSticker';
import CreateAccount from '#pages/CreateAccount';
import About from '#pages/About';

export default function Router()
{
    return (
        <Routes>
          <Route path="/" element={<Home />} />
          <Route path="/create" element={<Create />} />
          <Route path="/prebuilts" element={<Prebuilts />} />
          <Route path="/community" element={<Community />} />
          <Route path="/UserProfile" element={<UserProfile />} />
          <Route path="/MyBuilds" element={<MyBuilds />} />
          <Route path="/Login" element={<Login />} />
          <Route path="/community/pc" element={<CommPc />} />
          <Route path="/community/sticker" element={<CommStick />} />
          <Route path="/CreateAccount" element={<CreateAccount />} />
          <Route path="/about" element={<About />} />
        </Routes>
    )
}
