import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { BoundField, Button } from "@/components";
import { clientContactSchema, type ClientContact } from "../types";

interface ClientContactFormProps {
    onAdd: (contact: ClientContact) => void;
    onCancel: () => void;
}

const ContactField = BoundField<ClientContact>;

export const ClientContactForm = ({ onAdd, onCancel }: ClientContactFormProps) => {
    const { handleSubmit, reset } = useForm<ClientContact>({
        resolver: zodResolver(clientContactSchema),
        defaultValues: { firstName: "", lastName: "", jobTitle: "", email: "", phoneNumber: "" },
    });

    const submit = handleSubmit((contact) => {
        onAdd(contact);
        reset();
    });

    return (
        <div className="mb-4 rounded-lg border border-gray-200 bg-white p-4">
            <div className="grid grid-cols-1 md:grid-cols-2 gap-4">

                <ContactField name="firstName" placeholder="Enter first name" />
                <ContactField name="lastName" placeholder="Enter last name" />
                <ContactField name="jobTitle" placeholder="Enter job title" />
                <ContactField name="email" type="email" placeholder="email@example.com" />
                <ContactField name="phoneNumber" type="tel" placeholder="0412 345 678" />

            </div>
            <div className="mt-4 flex justify-end gap-3">
                <Button type="button" theme="secondary" onClick={onCancel}>Cancel</Button>
                <Button type="button" onClick={submit}>Save Contact</Button>
            </div>
        </div>
  );
};