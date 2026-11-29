import { useState } from "react"
import { useForm } from "@tanstack/react-form"
import { useNavigate, useSearchParams } from "react-router-dom"
import { toast } from "sonner"
import { asApiError, routeApiErrorToForm } from "@/shared/lib/error-mapper"
import {
  useResendVerificationMutation,
  useVerifyEmailMutation,
} from "../service/api"
import { verifyEmailFormSchema } from "../models/schemas"

const FIELD_NAMES = ["email", "otp"] as const

/**
 * View model for the verify-email page: consumes the emailed 6-digit code.
 * The email arrives prefilled from the register flow (?email=…); success
 * returns to the sign-in page. "Resend" emails a fresh code and toasts.
 */
export function useVerifyEmailForm() {
  const navigate = useNavigate()
  const [searchParams] = useSearchParams()
  const verify = useVerifyEmailMutation()
  const resend = useResendVerificationMutation()
  const [formError, setFormError] = useState<string | null>(null)

  const form = useForm({
    defaultValues: { email: searchParams.get("email") ?? "", otp: "" },
    validators: { onSubmit: verifyEmailFormSchema },
    onSubmit: async ({ value }) => {
      setFormError(null)
      try {
        await verify.mutateAsync({ email: value.email, otp: value.otp })
        toast.success("Email verified — you can sign in now.")
        navigate("/login", { replace: true })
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

  const resendCode = async () => {
    const email = form.state.values.email
    if (!email) {
      setFormError("Enter your email first, then resend the code.")
      return
    }
    setFormError(null)
    try {
      await resend.mutateAsync({ email })
      toast.success(`A new verification code was sent to ${email}.`)
    } catch {
      toast.error("Could not send a new code — try again in a moment.")
    }
  }

  return { form, formError, resendCode, isResending: resend.isPending }
}
