# Glossary

**Shutdown timer**: one countdown from a chosen duration to a shutdown request.

**Duration**: the whole minutes that the user chooses before a countdown, from 1 to 1440.

**Countdown**: a started shutdown timer that is running or paused. Only a countdown can be canceled.

**Expiry**: the moment when the remaining time of a running countdown reaches zero.

**Shutdown request**: the app's single request to Windows at expiry. Windows can refuse it.

**Outcome**: how the last countdown ended: canceled, shutdown requested, or shutdown failed.
