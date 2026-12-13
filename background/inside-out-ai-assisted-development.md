# Inside-Out AI-Assisted Development

AI coding agents offer two fundamentally different ways to develop software. In **outside-in development**, the human defines requirements, reviews plans, and delegates implementation to AI. In **inside-out development**, the human remains the primary builder, while AI accelerates the work surrounding construction. Both approaches have value, but they optimize for different things.

## Traction: the value of building

Software development is fundamentally an act of discovery. As developers construct software, they learn not only how it works but what it could become. This understanding, which I call **traction**, is a predictive mental model of a system: the ability to anticipate the consequences of changes, assess risks, negotiate requirements, and discover new opportunities.

Traction comes primarily from wrestling with decisions and experiencing their consequences, not from typing code or reviewing someone else's implementation. AI can generate changes far faster than humans can absorb them. As traction declines, making changes personally becomes harder, delegating to AI becomes more attractive, and further delegation accelerates the loss. Eventually, developers can find themselves acting purely as product managers for systems they can no longer confidently direct or independently evaluate.

## Choosing the right approach

Not all software requires the same investment in traction. **Single-throw software** has relatively well-understood requirements and a low expected rate of change. It may be large, valuable, or long-lived; what distinguishes it is the stability of its purpose. Outside-in development is often an excellent fit.

**Evolving software** has uncertain or changing requirements and substantial ongoing development. Here, traction supports not only maintenance but innovation and informed technical accountability. The greater the uncertainty, projected rate of change, and potential value of innovation, the stronger the case for inside-out development. The same distinction applies within a system: stable, well-encapsulated mechanisms may be delegated even when the evolving business logic should remain human-led.

## Putting inside-out development into practice

The objective is to make production construction as much an act of design, and as little an act of troubleshooting or requirements discovery, as possible.

- **Before construction:** Humans and AI identify uncertainties. AI conducts targeted spikes, experiments, and throwaway prototypes, producing concise, evidence-backed findings that humans can readily absorb.
- **During construction:** Humans make the semantic decisions that shape enduring code, including its domain model, business logic, and implementation design. AI removes obstacles and acts as a proactive rubber duck, eliciting reasoning rather than supplying ready-made solutions.
- **After construction:** AI handles documentation, testing, functional code review, and failure diagnosis. Humans retain ownership of decisions about how the software should change.

The guiding principle is to remove unproductive friction while preserving the constructive engagement that builds traction. Human collaboration and mentorship remain valuable parts of this process.

## The hypothesis

The most productive engineering organizations may be those that maximize the benefits of AI while preserving valuable human traction. This is an economic hypothesis, not a claim that human-led construction will always be superior. As AI capabilities and costs evolve, so will the optimal division of labor.

Rather than measuring progress solely by how quickly we generate code, we should ask how effectively we can continue to understand, direct, and evolve the software we build.
