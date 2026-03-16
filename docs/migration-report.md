# Migration Report

**Project**: None

**Frontend generated**: No

**Frontend files count**: 0

**Backend files generated**: 77

**API endpoints discovered**: 0

## Component coverage gaps (PHP pages with no Angular component)

- admin\includes\header.php
- enroll-history.php
- admin\check_availability.php
- admin\course.php
- includes\header.php
- admin\change-password.php
- index.php
- pincode-verification.php
- admin\edit-course.php
- admin\level.php
- enroll.php
- print.php
- admin\student-registration.php
- includes\footer.php
- admin\user-log.php
- admin\includes\menubar.php
- admin\print.php
- admin\edit-student-profile.php
- admin\enroll-history.php
- my-profile.php
- admin\session.php
- admin\index.php
- includes\menubar.php
- admin\manage-students.php
- admin\department.php
- admin\logout.php
- admin\includes\config.php
- check_availability.php
- includes\config.php
- admin\includes\footer.php
- change-password.php
- admin\semester.php
- logout.php

## Migration Plan

No automated migration plan generated. Manual review recommended.

## Frontend Coverage (PHP page -> Angular route mapping)

- **change-password** -> `/change-password` Confidence: 0.60
- **enroll-history** -> `/enroll-history` Confidence: 0.60
- **enroll** -> `/enroll` Confidence: 0.60
- **index** -> `/index` Confidence: 0.60
- **my-profile** -> `/my-profile` Confidence: 0.60
- **pincode-verification** -> `/pincode-verification` Confidence: 0.60
- **print** -> `/print` Confidence: 0.60
- **admin-change-password** -> `/admin/change-password` Confidence: 0.60
- **admin-course** -> `/admin/course` Confidence: 0.60
- **admin-department** -> `/admin/department` Confidence: 0.60
- **admin-edit-course** -> `/admin/edit-course` Confidence: 0.60
- **admin-edit-student-profile** -> `/admin/edit-student-profile` Confidence: 0.60
- **admin-enroll-history** -> `/admin/enroll-history` Confidence: 0.60
- **admin-index** -> `/admin/index` Confidence: 0.60
- **admin-level** -> `/admin/level` Confidence: 0.60
- **admin-manage-students** -> `/admin/manage-students` Confidence: 0.60
- **admin-print** -> `/admin/print` Confidence: 0.60
- **admin-semester** -> `/admin/semester` Confidence: 0.60
- **admin-session** -> `/admin/session` Confidence: 0.60
- **admin-student-registration** -> `/admin/student-registration` Confidence: 0.60
- **admin-user-log** -> `/admin/user-log` Confidence: 0.60
- **admin-includes-header** -> `/admin/includes/header` Confidence: 0.60
- **includes-header** -> `/includes/header` Confidence: 0.60

## Generated Angular Components / Files

No Angular files generated.

## Preprocessed PHP (intent summary)

- change-password.php: intent=login forms=1 tables=0 loops=0 includes=4
- check_availability.php: intent=generic forms=0 tables=0 loops=0 includes=1
- enroll-history.php: intent=report forms=0 tables=1 loops=0 includes=4
- enroll.php: intent=report forms=1 tables=0 loops=0 includes=4
- index.php: intent=login forms=1 tables=0 loops=0 includes=3
- logout.php: intent=generic forms=0 tables=0 loops=0 includes=1
- my-profile.php: intent=report forms=1 tables=0 loops=0 includes=4
- pincode-verification.php: intent=login forms=1 tables=0 loops=0 includes=4
- print.php: intent=report forms=0 tables=1 loops=0 includes=1
- admin\change-password.php: intent=login forms=1 tables=0 loops=0 includes=4
- admin\check_availability.php: intent=generic forms=0 tables=0 loops=0 includes=1
- admin\course.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\department.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\edit-course.php: intent=form forms=1 tables=0 loops=0 includes=4
- admin\edit-student-profile.php: intent=report forms=1 tables=0 loops=0 includes=4
- admin\enroll-history.php: intent=report forms=0 tables=1 loops=0 includes=4
- admin\index.php: intent=login forms=1 tables=0 loops=0 includes=3
- admin\level.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\logout.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\manage-students.php: intent=confirmation-dialog forms=0 tables=1 loops=0 includes=4
- admin\print.php: intent=report forms=0 tables=1 loops=0 includes=1
- admin\semester.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\session.php: intent=crud-form forms=1 tables=1 loops=0 includes=4
- admin\student-registration.php: intent=login forms=1 tables=0 loops=0 includes=4
- admin\user-log.php: intent=generic forms=0 tables=1 loops=0 includes=4
- admin\includes\config.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\includes\footer.php: intent=generic forms=0 tables=0 loops=0 includes=0
- admin\includes\header.php: intent=report forms=0 tables=0 loops=0 includes=0
- admin\includes\menubar.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\config.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\footer.php: intent=generic forms=0 tables=0 loops=0 includes=0
- includes\header.php: intent=report forms=0 tables=0 loops=0 includes=1
- includes\menubar.php: intent=generic forms=0 tables=0 loops=0 includes=0

## API Endpoints (summary)

No API contract available.

## TSC / TypeScript check (truncated)

No TSC log available.

## Manual review / notes

- Validate endpoints and DTO mappings manually.
- Check generated component templates that referenced raw PHP logic (e.g., server-side includes, sessions).
- Review any low-confidence pages/components reported by the UI extraction chain.

## Quick QA checklist

- [ ] Auth flow validated (login/refresh)
- [ ] Reactive forms validated
- [ ] Lazy loading applied for each feature
- [ ] TrackBy applied for large lists
- [ ] TSC errors zero
- [ ] Manual mapping of PHP includes -> shared components
