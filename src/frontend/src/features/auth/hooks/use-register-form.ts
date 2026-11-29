import { useState } from "react"
import { useForm } from "@tanstack/react-form"
import { asApiError, routeApiErrorToForm } from "@/shared/lib/error-mapper"
import { useRegisterMutation } from "../service/api"
import { registerFormSchema } from "../models/schemas"

const FIELD_NAMES = ["email", "password"] as const

/**
 * View model for the registration page. The backend returns 204 with no
 * session — the account must verify its emailed code first — so success
 * swaps the page to a "check your email" confirmation.
 * EMAIL_ALREADY_REGISTERED is routed to the email field by the shared
 * error mapper's code registry.
 */
export function useRegisterForm() {
  const register = useRegisterMutation()
  const [formError, setFormError] = useState<string | null>(null)
  const [registeredEmail, setRegisteredEmail] = useState<string | null>(null)

  const form = useForm({
    defaultValues: { email: "", password: "", confirmPassword: "" },
    validators: { onSubmit: registerFormSchema },
    onSubmit: async ({ value }) => {
      setFormError(null)
      try {
        await register.mutateAsync({
          email: value.email,
          password: value.password,
        })
        setRegisteredEmail(value.email)
      } catch (error) {
        const apiError = asApiError(error)
        if (!apiError) throw error
        const { formError: serverError, fieldErrors } = routeApiErrorToForm(
          apiError,
          FIELD_NAMES
        )
        if (serverError) setFormError(serverError)
        else
          form.setErrorMap({
            onSubmit: { form: undefined, fields: fieldErrors },
          })
      }
    },
  })

  return { form, formError, registeredEmail }
}
