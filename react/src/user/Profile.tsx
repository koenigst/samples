import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";

type UserFormData = {
    name: string,
    eMail: string,
}

export default function Profile() {
    const [name, setName] = useState<string | undefined>();

    const { register, handleSubmit, formState, setValue, } = useForm<UserFormData>();

    useEffect(
        () => {
            function handle(event: ClipboardEvent) {
                if (event.clipboardData) {
                    setValue('name', event.clipboardData?.getData('text/plain'));
                }
            }

            window.addEventListener('paste', handle);

            return () => {
                window.removeEventListener('paste', handle);
            }
        },
        [setValue]);

    function onSubmit(data: UserFormData) {
        setName(data.name);
        console.log(data.eMail);
    }

    return (
        <>
            <p>Hello, {name ?? 'Anonymous'}!</p>

            <form onSubmit={handleSubmit(onSubmit)}>
                <label>Username:
                    <input
                        type="text"
                        {...register('name', {
                            required: { value: true, message: 'Name is required.', },
                            maxLength: { value: 16, message: 'Name is too long.', },
                        })} />

                    {formState.errors.name && <span>{formState.errors.name.message}</span>}
                </label>
                <label>E-Mail:
                    <input
                        type="email"
                        {...register('eMail', {
                            required: { value: true, message: 'E-Mail is required.', },
                        })}
                    />

                    {formState.errors.eMail && <span>{formState.errors.eMail.message}</span>}
                </label>

                <button type="submit">submit</button>
            </form>
        </>
    );
}