import React, { Component } from 'react';
import { Link } from 'react-router-dom'
import { Adder } from './Adder'

export class Course extends Component {
    static displayName = Course.name;

    constructor(props) {
        super(props);
        this.state = {
            course: null,
            id: 0,
            loading: true,
            formCall: false,
            isAuthenticated: false,
            isSubscribed: false,
            reviewText: '',
            loadReviews: false,
            isVoted: false
        };
        this.handleChange = this.handleChange.bind(this);
        this.handleDelete = this.handleDelete.bind(this);
        this.handleAddStep = this.handleAddStep.bind(this);
        this.subscribe = this.subscribe.bind(this);
        this.sendReview = this.sendReview.bind(this);
        this.sendNegative = this.sendNegative.bind(this);
        this.sendPositive = this.sendPositive.bind(this);
    }

    componentDidMount() {
        if (window.sessionStorage.getItem('role')) {
            this.setState({ isAuthenticated: true })
        }
        this.state.id = this.props.match.params.id;
        this.populateCourseData();
    }

    async handleDelete(e) {
        e.preventDefault();
        let flag = await this.delete();
        this.setState({ loading: flag });
        this.props.history.push("/");
    }

    handleChange(event) {
        this.setState({ reviewText: event.target.value });
    }

    async delete() {
        const response = await fetch(`courses/${this.state.id}`, {
            method: 'Delete',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        });
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        this.setState({ loading: false });
        return true;
    }

    handleAddStep() {
        this.setState({ formCall: true })
    }

    async sendNegative() {
        if (this.state.isVoted) {
            alert("You have already voted!")
        }
        else if (!window.sessionStorage.getItem('token')) {
            alert("Please log in!")
        } else {
            const response = await fetch(`courses/${this.state.id}?mark=-1`, {
                method: 'OPTIONS',
                headers: {
                    "Authorization": "Bearer " + window.sessionStorage.getItem('token')
                }
            })
            if (response.status != 200) {
                if (response.status == 401) {
                    alert("You need authorized!")
                } else {
                    const data = await response.json();
                    alert(data.message)
                }
            }
        }
        this.props.history.push("/")
        this.props.history.push(`/course/${this.state.id}`)
    }

    async sendPositive() {
        if (this.state.isVoted) {
            alert("You have already voted!")
        }
        else if (!window.sessionStorage.getItem('token')) {
             alert("Please log in!")
        } else {
            const response = await fetch(`courses/${this.state.id}?mark=1`, {
                method: 'OPTIONS',
                headers: {
                    "Authorization": "Bearer " + window.sessionStorage.getItem('token')
                }
            })
            if (response.status != 200) {
                if (response.status == 401) {
                    alert("You need authorized!")
                } else {
                    const data = await response.json();
                    alert(data.message)
                }
            }
        }
        this.props.history.push("/")
        this.props.history.push(`/course/${this.state.id}`)
    }

    async subscribe() {
        const response = await fetch(`courses/subscribe/${this.state.id}`, {
            method: 'GET',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        })
        if (response.status != 200){
            alert("You need to log in!")
        }
        else {
            this.setState({isSubscribed: true})
        }
    }

    async sendReview() {
        const review = {
            text: this.state.reviewText
        }

        const response = await fetch(`courses/${this.state.id}/reviews`, {
            method: 'PUT',
            body: JSON.stringify(review),
            headers: {
                "Content-Type": "application/json",
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        })
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        this.props.history.push("/")
        this.props.history.push(`/course/${this.state.id}`)
    }

    async populateCourseData() {
        const response = await fetch(`courses/${this.state.id}`, {
            method: 'GET',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        });
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        }
        else {
            const data = await response.json();
            if (data.course.creator.username == window.sessionStorage.getItem('username'))
                this.setState({ isAuthenticated: true })
            if (data.course.reviews) {
                this.setState({ loadReviews: true })
            }
            this.setState({ course: data.course, loading: false, isSubscribed: data.isSubscribed, isVoted: data.isVoted });

        }
    }

    static renderCourseCard(course, obj) {
        return (
            <div>
                <div className="card" style={{ "width": "100%" }}>
                    <div className="card-body">
                        <h1 className="card-title">{course.name}</h1>
                        <h6 className="card-subtitle mb-2 text-muted">{course.subject}: {course.subjectArea}</h6>
                        <h6 className="card-subtitle mb-2 text-muted">Created: {new Date(course.dateCreation).toISOString().split('T')[0]}</h6>
                        <h6 className="card-subtitle mb-2 text-muted">Rate: {course.rate}</h6>
                        <p className="card-text">{course.description}</p>
                        <h5 className="card-subtitle">Author: {course.creator.username}</h5>
                        
                        <br />
                        {!obj.state.isSubscribed ? <Link onClick={obj.subscribe} className="card-link">Subscribe</Link> : null}
                        <Link to="" className="card-link">Back to courses</Link>
                        <button className="btn_flt_nav float-right" onClick={obj.sendNegative} >-</button>
                        <button className="btn_flt_nav float-right" onClick={obj.sendPositive} >+</button>
                    </div>
                </div>
                <div className="card" style={{ "width": "100%" }}>
                    <div className="card-body">
                        {course.steps.map(step =>
                            <div>
                                <h5 className="card-title"><Link to={{
                                    pathname: course.id + `/step/${step.id}` ,
                                    courseId: course.id,
                                    isAuth: obj.state.isAuthenticated,
                                    isSubscribed: obj.state.isSubscribed
                                }}>{step.numberOfSteps}. {step.header}</Link> {step.isCompleted ? <p>Completed</p>
                                        : null}</h5>
                            </div>
                        )}
                    </div>
                </div>
               
            </div>
        )
    }

    static renderCourseReviews(reviews) {
        return (
            <div>
                {reviews.map(review =>
                    <div className="card" style={{ "width": "100%" }}>
                        <div className="card-body">
                            <h5 className="card-title">{review.author.username}</h5>
                            <h6 className="card-subtitle mb-2 text-muted">Created: {new Date(review.dateCreation).toISOString().split('T')[0]}</h6>
                            <p className="card-text">{review.text}</p>
                        </div>
                    </div>
                )}
            </div>
            )
    }

    render() {
        let contents = this.state.loading
            ? <p><em>Loading...</em></p>
            : Course.renderCourseCard(this.state.course, this);
        return (
            <div style={{ "padding": "0 245px" }}>
                <br />
                <br />
                <br />
                {contents}

                {this.state.isAuthenticated ?
                    <div className="card" style={{ "width": "100%" }}>
                        <div className="card-body">
                            <button className="btn_flt_nav" onClick={this.handleAddStep}>Add step</button>
                            <Link className="btn_flt_nav" onClick={this.handleDelete} >Delete course</Link>
                            <Link to={{
                                pathname: `/create/${this.state.id}`,
                                courseId: this.state.id
                            }} className="card-link">Edit course</Link>
                        </div>
                    </div>
                    : null}

                {this.state.formCall ? <Adder id={this.state.id} history={this.props.history} /> : null}

                {(this.state.loadReviews && !this.state.loading) ? Course.renderCourseReviews(this.state.course.reviews) : null}
                <div className="card" style={{ "width": "100%" }}>
                    <div className="card-body">
                        <h5 className="card-title">Leave review!</h5>
                        <input type="text" name="description" maxlength="50" className="form-control" onChange={this.handleChange} id="inputDescription" placeholder="Interesting!" />
                    </div>
                    <div class="card-footer bg-transparent border-secondary">
                        <button className="btn_flt_nav float-right" onClick={this.sendReview} > Comment</button>
                        </div>
                   
                </div>
            </div>
        )
    }
}