import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { addRiskCheck, getRiskCheck, runPhotoCheck, runPriceCheck, runTextCheck, toInput, updateRiskCheck } from '../../api/riskChecks.js'
import PriceCheckBox from './PriceCheckBox.jsx'
import './riskchecks.css'

const today = () => new Date().toISOString().slice(0, 10)

// ADD and EDIT a risk check (RSC-25, RSC-26). The API runs RiskCheck.Valid() and returns any errors.
// "Run price check" (RSC-31) compares the listing with the price benchmark and suggests a score.
export default function RiskCheckForm() {
  const { id } = useParams()
  const editing = Boolean(id)
  const navigate = useNavigate()
  const [form, setForm] = useState({
    listingId: '', riskScore: '', flags: '', reviewNote: '', checkedDate: today(), userNotified: false,
  })
  const [error, setError] = useState('')
  const [saving, setSaving] = useState(false)
  const [price, setPrice] = useState(null)
  const [priceError, setPriceError] = useState('')
  const [checking, setChecking] = useState(false)
  const [advertText, setAdvertText] = useState('')
  const [textResult, setTextResult] = useState(null)
  const [textError, setTextError] = useState('')
  const [checkingText, setCheckingText] = useState(false)
  const [photoRef, setPhotoRef] = useState('')
  const [photo, setPhoto] = useState(null)
  const [photoError, setPhotoError] = useState('')
  const [checkingPhoto, setCheckingPhoto] = useState(false)

  useEffect(() => {
    if (!editing) return
    getRiskCheck(id).then((c) => setForm(toInput(c))).catch((e) => setError(e.message))
  }, [editing, id])

  function change(e) {
    const { name, value, type, checked } = e.target
    setForm({ ...form, [name]: type === 'checkbox' ? checked : value })
    if (name === 'listingId') {
      setPrice(null)
      setPriceError('')
    }
  }

  async function checkPrice() {
    setPrice(null)
    setPriceError('')
    if (!form.listingId) {
      setPriceError('Enter a listing ID first.')
      return
    }
    setChecking(true)
    try {
      setPrice(await runPriceCheck(form.listingId))
    } catch (e) {
      setPriceError(e.message)
    } finally {
      setChecking(false)
    }
  }

  // Puts the suggested score in the form and adds the price finding to the flags
  function applySuggestion() {
    const flags = form.flags.trim()
    const alreadyThere = flags.includes(price.flag)
    setForm({
      ...form,
      riskScore: Math.max(Number(form.riskScore) || 0, price.suggestedScore),
      flags: alreadyThere ? flags : (flags ? `${price.flag}; ${flags}` : price.flag).slice(0, 500),
    })
  }

  // TEXT CHECK (RSC-32): scan the pasted advert text for scam phrases
  async function checkText() {
    setTextResult(null)
    setTextError('')
    if (!advertText.trim()) {
      setTextError('Paste the advert text first.')
      return
    }
    setCheckingText(true)
    try {
      setTextResult(await runTextCheck(advertText))
    } catch (e) {
      setTextError(e.message)
    } finally {
      setCheckingText(false)
    }
  }

  // Puts the text-check score in the form and adds the matched phrases to the flags
  function applyTextSuggestion() {
    const flags = form.flags.trim()
    const alreadyThere = flags.includes(textResult.flag)
    setForm({
      ...form,
      riskScore: Math.max(Number(form.riskScore) || 0, textResult.suggestedScore),
      flags: alreadyThere ? flags : (flags ? `${textResult.flag}; ${flags}` : textResult.flag).slice(0, 500),
    })
  }

  // PHOTO CHECK (RSC-33): check a photo URL or hash against the reused-photo list
  async function checkPhoto() {
    setPhoto(null)
    setPhotoError('')
    if (!photoRef.trim()) {
      setPhotoError('Enter a photo URL or hash first.')
      return
    }
    setCheckingPhoto(true)
    try {
      setPhoto(await runPhotoCheck(photoRef))
    } catch (e) {
      setPhotoError(e.message)
    } finally {
      setCheckingPhoto(false)
    }
  }

  function applyPhotoSuggestion() {
    const flags = form.flags.trim()
    const alreadyThere = flags.includes(photo.flag)
    setForm({
      ...form,
      riskScore: Math.max(Number(form.riskScore) || 0, photo.suggestedScore),
      flags: alreadyThere ? flags : (flags ? `${photo.flag}; ${flags}` : photo.flag).slice(0, 500),
    })
  }

  async function save(e) {
    e.preventDefault()
    setSaving(true)
    setError('')
    const data = {
      ...form,
      listingId: Number(form.listingId),
      riskScore: Number(form.riskScore),
      reviewNote: form.reviewNote.trim() === '' ? null : form.reviewNote,
    }
    try {
      if (editing) {
        await updateRiskCheck(id, data)
        navigate(`/riskchecks/${id}`, { state: { message: 'Risk check saved.' } })
      } else {
        const created = await addRiskCheck(data)
        navigate(`/riskchecks/${created.riskCheckId}`, { state: { message: 'Risk check added.' } })
      }
    } catch (e2) {
      setError(e2.message)
      setSaving(false)
    }
  }

  return (
    <>
      <h1>{editing ? `Edit risk check ${id}` : 'Add risk check'}</h1>
      {error && <div className="message error">{error}</div>}

      <form className="card rc-form" onSubmit={save} noValidate>
        <div>
          <label htmlFor="listingId">Listing ID</label>
          <input id="listingId" name="listingId" type="number" min="1" value={form.listingId} onChange={change} />
          <span className="hint">The listing that was checked.</span>
        </div>
        <div className="price-run">
          <button className="btn secondary" type="button" onClick={checkPrice} disabled={checking}>
            {checking ? 'Checking…' : 'Run price check'}
          </button>
          <span className="hint">Compares the rent per m² with the price benchmark for the listing's city.</span>
        </div>

        {priceError && <div className="full message error">{priceError}</div>}
        {price && (
          <div className="full">
            <PriceCheckBox result={price} />
            <button className="btn" type="button" onClick={applySuggestion} style={{ marginTop: '0.5rem' }}>
              Use suggested score ({price.suggestedScore}) and add the finding to Flags
            </button>
          </div>
        )}

        <div className="full">
          <label htmlFor="advertText">Advert text (optional – for the scam-phrase check)</label>
          <textarea id="advertText" rows="3" value={advertText}
            onChange={(e) => { setAdvertText(e.target.value); setTextResult(null); setTextError('') }}
            placeholder="Paste the rental advert here, then click Check text." />
          <button className="btn secondary" type="button" onClick={checkText} disabled={checkingText} style={{ marginTop: '0.5rem' }}>
            {checkingText ? 'Checking…' : 'Check text for scam phrases'}
          </button>
          <span className="hint">Looks for phrases common in scams, like asking for a deposit before a viewing.</span>
        </div>

        {textError && <div className="full message error">{textError}</div>}
        {textResult && (
          <div className="full price-box">
            <h3>Text check</h3>
            {textResult.matchedPhrases.length > 0 ? (
              <>
                <p>Found {textResult.matchedPhrases.length} scam phrase(s): {textResult.matchedPhrases.join('; ')}</p>
                <p>Suggested score: {textResult.suggestedScore}</p>
                <button className="btn" type="button" onClick={applyTextSuggestion}>
                  Use suggested score ({textResult.suggestedScore}) and add the finding to Flags
                </button>
              </>
            ) : (
              <p>No known scam phrases found in the text.</p>
            )}
          </div>
        )}

        <div className="full">
          <label htmlFor="photoRef">Photo URL or hash (optional – for the photo reuse check)</label>
          <input id="photoRef" value={photoRef}
            onChange={(e) => { setPhotoRef(e.target.value); setPhoto(null); setPhotoError('') }}
            placeholder="Paste the advert's photo URL, then click Check photo." />
          <button className="btn secondary" type="button" onClick={checkPhoto} disabled={checkingPhoto} style={{ marginTop: '0.5rem' }}>
            {checkingPhoto ? 'Checking…' : 'Check photo for reuse'}
          </button>
          <span className="hint">Checks whether the photo has been reported as reused in other scam adverts.</span>
        </div>

        {photoError && <div className="full message error">{photoError}</div>}
        {photo && (
          <div className="full price-box">
            <h3>Photo check</h3>
            <p>{photo.flag}</p>
            {photo.isReused && (
              <button className="btn" type="button" onClick={applyPhotoSuggestion}>
                Use suggested score ({photo.suggestedScore}) and add the finding to Flags
              </button>
            )}
          </div>
        )}

        <div>
          <label htmlFor="riskScore">Risk score (0–100)</label>
          <input id="riskScore" name="riskScore" type="number" min="0" max="100" value={form.riskScore} onChange={change} />
        </div>
        <div className="full">
          <label htmlFor="flags">Flags</label>
          <textarea id="flags" name="flags" rows="3" maxLength="500" value={form.flags} onChange={change} />
          <span className="hint">Reasons found, separated by semicolons. 1–500 characters ({form.flags.length}/500).</span>
        </div>
        <div className="full">
          <label htmlFor="reviewNote">Review note (optional)</label>
          <textarea id="reviewNote" name="reviewNote" rows="2" maxLength="250" value={form.reviewNote} onChange={change} />
          <span className="hint">Up to 250 characters ({form.reviewNote.length}/250).</span>
        </div>
        <div>
          <label htmlFor="checkedDate">Checked date</label>
          <input id="checkedDate" name="checkedDate" type="date" max={today()} value={form.checkedDate} onChange={change} />
        </div>
        <div className="check">
          <input id="userNotified" name="userNotified" type="checkbox" checked={form.userNotified} onChange={change} />
          <label htmlFor="userNotified">User has read the report</label>
        </div>
        <div className="buttons">
          <button className="btn" type="submit" disabled={saving}>{saving ? 'Saving…' : 'Save'}</button>
          <Link className="btn secondary" to={editing ? `/riskchecks/${id}` : '/riskchecks'}>Cancel</Link>
        </div>
      </form>
    </>
  )
}
