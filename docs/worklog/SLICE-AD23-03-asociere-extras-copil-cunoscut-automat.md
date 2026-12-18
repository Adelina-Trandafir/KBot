# SLICE-AD23-03 — Asociere manuală: copilul plătitorului cunoscut se alege singur

18.12.2026. La alegerea unei încasări al cărei plătitor este cunoscut (cod fiscal + cont, un singur plătitor activ, în toate subunitățile; copilul în subunitatea curentă), se aleg singure grupa, copilul și plătitorul; suma este restul. Altfel, nimic nu se schimbă. Aceeași regulă ca la previzualizarea automată.

Fișiere: `PYTHON/routes/adechit/bank_known_child.py` (nou, ruta `known-child`, 2 interogări noi), `extras_routes.py`, `static/js/adechit/bank-associations.js`, catalogul SQL (2 intrări), ajutor, ghid.
Verificat: pe baza locală `000_DEMO`, numai citire: interogările rulează; logica cu depozit de probă (potrivire unică, multiplă, altă subunitate, cont diferit, fără cont, extras inexistent). `000_DEMO` nu are subunități ADE, deci ruta nu a rulat cu date reale. Nevăzut în browser; nepublicat.
