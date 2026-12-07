import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { AutoGrid, BoundAddressSearch, BoundField, BoundSelect, Button, ButtonsRow, Form, } from '@/components';
import { ClientType, clientRequestSchema, type ClientRequest } from '@/features/clients/types';
import { ClientContactsSection } from './ClientContactsSection';
import { useSaveClient } from '../hooks/useSaveClient';

interface ClientFormProps {
    initialData?: ClientRequest | null;
    onSuccess: () => void;
    onCancel: () => void;
}

const clientTypeOptions = [
    { label: 'Individual', value: String(ClientType.Individual) },
    { label: 'Company', value: String(ClientType.Company) },
];

const defaultClientData: ClientRequest = {
    type: ClientType.Individual,
    companyName: '',
    abn: '',
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    address: null,
    contacts: [],
};

const ClientField = BoundField<ClientRequest>;
const ClientSelect = BoundSelect<ClientRequest>;
const ClientAddressSearch = BoundAddressSearch<ClientRequest>;

export const ClientForm = ({ initialData, onSuccess, onCancel }: ClientFormProps) => {
    const isEditMode = !!initialData;    
    const form = useForm<ClientRequest>({
        resolver: zodResolver(clientRequestSchema as any),
        defaultValues: initialData || defaultClientData,
    });
    const errors = form.formState.errors as Record<string, any>;


    const selectedType = Number(form.watch('type') ?? ClientType.Individual);

    const { mutate, isPending, error } = useSaveClient(isEditMode, onSuccess);   

    return (
        <Form
            form={form}
            onSubmit={(data) => mutate(data)}
            title={isEditMode ? 'Edit Client' : 'Add New Client'}
            description={isEditMode ? 'Update the details for this client.' : 'Fill in the form below to add a new client.'}>

            <ClientSelect name="type" label="Client Type" placeholder="Select client type" options={clientTypeOptions} />
            

            {selectedType === ClientType.Individual ? (
                <AutoGrid>
                    <ClientField name="firstName" placeholder="Enter first name" />
                    <ClientField name="lastName" placeholder="Enter last name" />
                </AutoGrid>
            ) : (
                <AutoGrid>
                    <ClientField name="companyName" placeholder="Enter company name" />
                    <ClientField name="abn" placeholder="Enter ABN" />
                </AutoGrid>
            )}

            <AutoGrid>
                <ClientField name="email" type="email" placeholder="email@example.com" />
                <ClientField name="phoneNumber" type="tel" placeholder="0412 345 678" />
            </AutoGrid>

            <ClientAddressSearch name="address" placeholder="Search for address" />
        

            {selectedType === ClientType.Company && (
              <ClientContactsSection control={form.control} error={errors.contacts?.root?.message ?? errors.contacts?.message} />
            )}

            {error && <div className="text-red-500">{error.message}</div>}

            <ButtonsRow>
                <Button type="button" onClick={onCancel} disabled={isPending} theme="secondary">
                    Cancel
                </Button>
                <Button type="submit" disabled={isPending}>
                    {isPending ? 'Saving...' : isEditMode ? 'Save Changes' : 'Add Client'}
                </Button>
            </ButtonsRow>
        </Form>
    );
};
