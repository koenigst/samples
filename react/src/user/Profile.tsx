import { useState } from "react";

export default function Profile() {
    const [name, setName] = useState('Anonymous');

    return (
        <>
            <p>Hello, {name}!</p>
            <label>Username:
                <input name="username" type="text" value={name} onChange={v => setName(v.target.value)} />
            </label>
        </>
    );
}