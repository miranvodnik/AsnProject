//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule statement-expression
	//

	[DataContract]
	public class	statement_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule statement-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule statement-expression
		{
			g_statement_expression_1 = 1,	// null-conditional-invocation-expression

			g_statement_expression_2 = 2,	// invocation-expression

			g_statement_expression_3 = 3,	// object-creation-expression

			g_statement_expression_4 = 4,	// assignment

			g_statement_expression_5 = 5,	// post-increment-expression

			g_statement_expression_6 = 6,	// post-decrement-expression

			g_statement_expression_7 = 7,	// pre-increment-expression

			g_statement_expression_8 = 8,	// pre-decrement-expression

			g_statement_expression_9 = 9,	// await-expression

		};
		#endregion
		#region production markers associated with the syntax rule statement-expression

		// markers associated with production: statement-expression -> null-conditional-invocation-expression

		public enum production_marker_1 : ushort
		{
			m_null_conditional_invocation_expression,
			final
		};

		// markers associated with production: statement-expression -> invocation-expression

		public enum production_marker_2 : ushort
		{
			m_invocation_expression,
			final
		};

		// markers associated with production: statement-expression -> object-creation-expression

		public enum production_marker_3 : ushort
		{
			m_object_creation_expression,
			final
		};

		// markers associated with production: statement-expression -> assignment

		public enum production_marker_4 : ushort
		{
			m_assignment,
			final
		};

		// markers associated with production: statement-expression -> post-increment-expression

		public enum production_marker_5 : ushort
		{
			m_post_increment_expression,
			final
		};

		// markers associated with production: statement-expression -> post-decrement-expression

		public enum production_marker_6 : ushort
		{
			m_post_decrement_expression,
			final
		};

		// markers associated with production: statement-expression -> pre-increment-expression

		public enum production_marker_7 : ushort
		{
			m_pre_increment_expression,
			final
		};

		// markers associated with production: statement-expression -> pre-decrement-expression

		public enum production_marker_8 : ushort
		{
			m_pre_decrement_expression,
			final
		};

		// markers associated with production: statement-expression -> await-expression

		public enum production_marker_9 : ushort
		{
			m_await_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule statement-expression

		// Constructor declaration(s) associated with production(s) of syntax rule statement-expression

		//
		// Constructor associated with the following production(s)
		// statement-expression -> null-conditional-invocation-expression

		//

		public statement_expression (null_conditional_invocation_expression p_null_conditional_invocation_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> invocation-expression

		//

		public statement_expression (invocation_expression p_invocation_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_invocation_expression = p_invocation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> object-creation-expression

		//

		public statement_expression (object_creation_expression p_object_creation_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_object_creation_expression = p_object_creation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> assignment

		//

		public statement_expression (assignment p_assignment) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_assignment = p_assignment;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> post-increment-expression

		//

		public statement_expression (post_increment_expression p_post_increment_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_post_increment_expression = p_post_increment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> post-decrement-expression

		//

		public statement_expression (post_decrement_expression p_post_decrement_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_post_decrement_expression = p_post_decrement_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> pre-increment-expression

		//

		public statement_expression (pre_increment_expression p_pre_increment_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pre_increment_expression = p_pre_increment_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> pre-decrement-expression

		//

		public statement_expression (pre_decrement_expression p_pre_decrement_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_8)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_pre_decrement_expression = p_pre_decrement_expression;
		}

		//
		// Constructor associated with the following production(s)
		// statement-expression -> await-expression

		//

		public statement_expression (await_expression p_await_expression) : base ((uint) ProductionID._statement_expression_ID, (uint) production_kind.g_statement_expression_9)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_await_expression = p_await_expression;
		}

		public statement_expression () { }

		// Copy constructor

		public statement_expression (statement_expression p_statement_expression) : base (p_statement_expression.id, p_statement_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_statement_expression.appInfo;
			switch ((production_kind) p_statement_expression.kind)
			{
				case production_kind.g_statement_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_conditional_invocation_expression = (p_statement_expression.m_null_conditional_invocation_expression != null) ? new null_conditional_invocation_expression (p_statement_expression.m_null_conditional_invocation_expression) : null) != null) m_null_conditional_invocation_expression.parent = this;
					break;
				case production_kind.g_statement_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_invocation_expression = (p_statement_expression.m_invocation_expression != null) ? new invocation_expression (p_statement_expression.m_invocation_expression) : null) != null) m_invocation_expression.parent = this;
					break;
				case production_kind.g_statement_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object_creation_expression = (p_statement_expression.m_object_creation_expression != null) ? new object_creation_expression (p_statement_expression.m_object_creation_expression) : null) != null) m_object_creation_expression.parent = this;
					break;
				case production_kind.g_statement_expression_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_assignment = (p_statement_expression.m_assignment != null) ? new assignment (p_statement_expression.m_assignment) : null) != null) m_assignment.parent = this;
					break;
				case production_kind.g_statement_expression_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_post_increment_expression = (p_statement_expression.m_post_increment_expression != null) ? new post_increment_expression (p_statement_expression.m_post_increment_expression) : null) != null) m_post_increment_expression.parent = this;
					break;
				case production_kind.g_statement_expression_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_post_decrement_expression = (p_statement_expression.m_post_decrement_expression != null) ? new post_decrement_expression (p_statement_expression.m_post_decrement_expression) : null) != null) m_post_decrement_expression.parent = this;
					break;
				case production_kind.g_statement_expression_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pre_increment_expression = (p_statement_expression.m_pre_increment_expression != null) ? new pre_increment_expression (p_statement_expression.m_pre_increment_expression) : null) != null) m_pre_increment_expression.parent = this;
					break;
				case production_kind.g_statement_expression_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_pre_decrement_expression = (p_statement_expression.m_pre_decrement_expression != null) ? new pre_decrement_expression (p_statement_expression.m_pre_decrement_expression) : null) != null) m_pre_decrement_expression.parent = this;
					break;
				case production_kind.g_statement_expression_9:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_await_expression = (p_statement_expression.m_await_expression != null) ? new await_expression (p_statement_expression.m_await_expression) : null) != null) m_await_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "statement_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new statement_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_null_conditional_invocation_expression?.Dispose ();
			m_invocation_expression?.Dispose ();
			m_object_creation_expression?.Dispose ();
			m_assignment?.Dispose ();
			m_post_increment_expression?.Dispose ();
			m_post_decrement_expression?.Dispose ();
			m_pre_increment_expression?.Dispose ();
			m_pre_decrement_expression?.Dispose ();
			m_await_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule statement-expression

		// Content changing function(s) associated with production(s) of syntax rule statement-expression

		//
		// Content changing function associated with following production(s)
		// statement-expression -> null-conditional-invocation-expression

		//

		public void change(null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> invocation-expression

		//

		public void change(invocation_expression p_invocation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_invocation_expression = p_invocation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> object-creation-expression

		//

		public void change(object_creation_expression p_object_creation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_object_creation_expression = p_object_creation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> assignment

		//

		public void change(assignment p_assignment)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_assignment = p_assignment;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> post-increment-expression

		//

		public void change(post_increment_expression p_post_increment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_post_increment_expression = p_post_increment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> post-decrement-expression

		//

		public void change(post_decrement_expression p_post_decrement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_post_decrement_expression = p_post_decrement_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> pre-increment-expression

		//

		public void change(pre_increment_expression p_pre_increment_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pre_increment_expression = p_pre_increment_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> pre-decrement-expression

		//

		public void change(pre_decrement_expression p_pre_decrement_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_8;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_pre_decrement_expression = p_pre_decrement_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// statement-expression -> await-expression

		//

		public void change(await_expression p_await_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_statement_expression_9;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_await_expression = p_await_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule statement-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_null_conditional_invocation_expression != null) && m_null_conditional_invocation_expression.checkInclusion (element) ||
				(m_invocation_expression != null) && m_invocation_expression.checkInclusion (element) ||
				(m_object_creation_expression != null) && m_object_creation_expression.checkInclusion (element) ||
				(m_assignment != null) && m_assignment.checkInclusion (element) ||
				(m_post_increment_expression != null) && m_post_increment_expression.checkInclusion (element) ||
				(m_post_decrement_expression != null) && m_post_decrement_expression.checkInclusion (element) ||
				(m_pre_increment_expression != null) && m_pre_increment_expression.checkInclusion (element) ||
				(m_pre_decrement_expression != null) && m_pre_decrement_expression.checkInclusion (element) ||
				(m_await_expression != null) && m_await_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule statement-expression

		//
		// emit production tree node associated with any production of syntax rule statement-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_statement_expression_1:
					// emit syntax tree node associated with production
					// statement-expression: null-conditional-invocation-expression

					s += m_null_conditional_invocation_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_2:
					// emit syntax tree node associated with production
					// statement-expression: invocation-expression

					s += m_invocation_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_3:
					// emit syntax tree node associated with production
					// statement-expression: object-creation-expression

					s += m_object_creation_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_4:
					// emit syntax tree node associated with production
					// statement-expression: assignment

					s += m_assignment.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_5:
					// emit syntax tree node associated with production
					// statement-expression: post-increment-expression

					s += m_post_increment_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_6:
					// emit syntax tree node associated with production
					// statement-expression: post-decrement-expression

					s += m_post_decrement_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_7:
					// emit syntax tree node associated with production
					// statement-expression: pre-increment-expression

					s += m_pre_increment_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_8:
					// emit syntax tree node associated with production
					// statement-expression: pre-decrement-expression

					s += m_pre_decrement_expression.Emit (depth - 1);
				break;
				case production_kind.g_statement_expression_9:
					// emit syntax tree node associated with production
					// statement-expression: await-expression

					s += m_await_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule statement-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "statement_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_statement_expression_1:
					// emit syntax tree node associated with production
					// statement-expression: null-conditional-invocation-expression

					s += m_null_conditional_invocation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_2:
					// emit syntax tree node associated with production
					// statement-expression: invocation-expression

					s += m_invocation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_3:
					// emit syntax tree node associated with production
					// statement-expression: object-creation-expression

					s += m_object_creation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_4:
					// emit syntax tree node associated with production
					// statement-expression: assignment

					s += m_assignment.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_5:
					// emit syntax tree node associated with production
					// statement-expression: post-increment-expression

					s += m_post_increment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_6:
					// emit syntax tree node associated with production
					// statement-expression: post-decrement-expression

					s += m_post_decrement_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_7:
					// emit syntax tree node associated with production
					// statement-expression: pre-increment-expression

					s += m_pre_increment_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_8:
					// emit syntax tree node associated with production
					// statement-expression: pre-decrement-expression

					s += m_pre_decrement_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_statement_expression_9:
					// emit syntax tree node associated with production
					// statement-expression: await-expression

					s += m_await_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule statement-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			statement_expression.production_kind kind = (statement_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case statement_expression.production_kind.g_statement_expression_1:
					// traverse syntax tree node associated with production
					// statement-expression: null-conditional-invocation-expression

						m_null_conditional_invocation_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_2:
					// traverse syntax tree node associated with production
					// statement-expression: invocation-expression

						m_invocation_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_3:
					// traverse syntax tree node associated with production
					// statement-expression: object-creation-expression

						m_object_creation_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_4:
					// traverse syntax tree node associated with production
					// statement-expression: assignment

						m_assignment.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_5:
					// traverse syntax tree node associated with production
					// statement-expression: post-increment-expression

						m_post_increment_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_6:
					// traverse syntax tree node associated with production
					// statement-expression: post-decrement-expression

						m_post_decrement_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_7:
					// traverse syntax tree node associated with production
					// statement-expression: pre-increment-expression

						m_pre_increment_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_8:
					// traverse syntax tree node associated with production
					// statement-expression: pre-decrement-expression

						m_pre_decrement_expression.Visit (visitor, appData);
				break;
				case statement_expression.production_kind.g_statement_expression_9:
					// traverse syntax tree node associated with production
					// statement-expression: await-expression

						m_await_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_null_conditional_invocation_expression?.reparent (this);
			m_invocation_expression?.reparent (this);
			m_object_creation_expression?.reparent (this);
			m_assignment?.reparent (this);
			m_post_increment_expression?.reparent (this);
			m_post_decrement_expression?.reparent (this);
			m_pre_increment_expression?.reparent (this);
			m_pre_decrement_expression?.reparent (this);
			m_await_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule statement-expression
		//

		public void _init ()
		{
			m_null_conditional_invocation_expression = null;
			m_invocation_expression = null;
			m_object_creation_expression = null;
			m_assignment = null;
			m_post_increment_expression = null;
			m_post_decrement_expression = null;
			m_pre_increment_expression = null;
			m_pre_decrement_expression = null;
			m_await_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule statement-expression

		// counter of all nodes associated with syntax rule statement-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule statement-expression
		[DataMember (Name = "m_null_conditional_invocation_expression")] public null_conditional_invocation_expression m_null_conditional_invocation_expression { get; private set; }
		[DataMember (Name = "m_invocation_expression")] public invocation_expression m_invocation_expression { get; private set; }
		[DataMember (Name = "m_object_creation_expression")] public object_creation_expression m_object_creation_expression { get; private set; }
		[DataMember (Name = "m_assignment")] public assignment m_assignment { get; private set; }
		[DataMember (Name = "m_post_increment_expression")] public post_increment_expression m_post_increment_expression { get; private set; }
		[DataMember (Name = "m_post_decrement_expression")] public post_decrement_expression m_post_decrement_expression { get; private set; }
		[DataMember (Name = "m_pre_increment_expression")] public pre_increment_expression m_pre_increment_expression { get; private set; }
		[DataMember (Name = "m_pre_decrement_expression")] public pre_decrement_expression m_pre_decrement_expression { get; private set; }
		[DataMember (Name = "m_await_expression")] public await_expression m_await_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule statement-expression

		// delegate function (callback) prototype associated with syntax rule statement-expression
		public delegate bool statement_expression_Callback (SyntaxTreeCallbackReason reason, statement_expression.production_kind kind, statement_expression p_statement_expression);

		// event associated with syntax rule statement-expression
		public event statement_expression_Callback statement_expression_Event;

		// event trigger associated with syntax rule statement-expression
		public bool Raise_statement_expression_Event (SyntaxTreeCallbackReason reason, statement_expression.production_kind kind, statement_expression p_statement_expression)
		{
			bool? status = statement_expression_Event?.Invoke (reason, kind, p_statement_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule statement-expression
		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression
		//

		public void Traverse (statement_expression p_statement_expression)
		{
			if (p_statement_expression.isLocked())
				return;
			p_statement_expression.dolock();
			statement_expression.production_kind kind = (statement_expression.production_kind) p_statement_expression.kind;
			p_statement_expression.turn_reset ();
			if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_statement_expression))
			switch (kind)
			{
				case statement_expression.production_kind.g_statement_expression_1:
					// traverse syntax tree node associated with production
					// statement-expression: null-conditional-invocation-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_null_conditional_invocation_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_2:
					// traverse syntax tree node associated with production
					// statement-expression: invocation-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_invocation_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_3:
					// traverse syntax tree node associated with production
					// statement-expression: object-creation-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_object_creation_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_4:
					// traverse syntax tree node associated with production
					// statement-expression: assignment

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_assignment);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_5:
					// traverse syntax tree node associated with production
					// statement-expression: post-increment-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_post_increment_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_6:
					// traverse syntax tree node associated with production
					// statement-expression: post-decrement-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_post_decrement_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_7:
					// traverse syntax tree node associated with production
					// statement-expression: pre-increment-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_pre_increment_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_8:
					// traverse syntax tree node associated with production
					// statement-expression: pre-decrement-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_pre_decrement_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_9:
					// traverse syntax tree node associated with production
					// statement-expression: await-expression

					if (Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression))
						Traverse (p_statement_expression.m_await_expression);
					p_statement_expression.turn_inc ();
					Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_statement_expression);
				break;
			}
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_statement_expression);
			p_statement_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule statement-expression
		//

		public void TraverseCommon (statement_expression p_statement_expression)
		{
			statement_expression.production_kind kind = (statement_expression.production_kind) p_statement_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_statement_expression))
			switch (kind)
			{
				case statement_expression.production_kind.g_statement_expression_1:
					// traverse syntax tree node associated with production
					// statement-expression: null-conditional-invocation-expression

						TraverseCommon (p_statement_expression.m_null_conditional_invocation_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_2:
					// traverse syntax tree node associated with production
					// statement-expression: invocation-expression

						TraverseCommon (p_statement_expression.m_invocation_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_3:
					// traverse syntax tree node associated with production
					// statement-expression: object-creation-expression

						TraverseCommon (p_statement_expression.m_object_creation_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_4:
					// traverse syntax tree node associated with production
					// statement-expression: assignment

						TraverseCommon (p_statement_expression.m_assignment);
				break;
				case statement_expression.production_kind.g_statement_expression_5:
					// traverse syntax tree node associated with production
					// statement-expression: post-increment-expression

						TraverseCommon (p_statement_expression.m_post_increment_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_6:
					// traverse syntax tree node associated with production
					// statement-expression: post-decrement-expression

						TraverseCommon (p_statement_expression.m_post_decrement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_7:
					// traverse syntax tree node associated with production
					// statement-expression: pre-increment-expression

						TraverseCommon (p_statement_expression.m_pre_increment_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_8:
					// traverse syntax tree node associated with production
					// statement-expression: pre-decrement-expression

						TraverseCommon (p_statement_expression.m_pre_decrement_expression);
				break;
				case statement_expression.production_kind.g_statement_expression_9:
					// traverse syntax tree node associated with production
					// statement-expression: await-expression

						TraverseCommon (p_statement_expression.m_await_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_statement_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule statement-expression

		//
		// create syntax tree node associated with production
		// statement-expression: null-conditional-invocation-expression

		//

		public statement_expression statement_expression_1 (null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_null_conditional_invocation_expression);
			p_null_conditional_invocation_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_1, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: invocation-expression

		//

		public statement_expression statement_expression_2 (invocation_expression p_invocation_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_invocation_expression);
			p_invocation_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_2, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: object-creation-expression

		//

		public statement_expression statement_expression_3 (object_creation_expression p_object_creation_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_object_creation_expression);
			p_object_creation_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_3, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: assignment

		//

		public statement_expression statement_expression_4 (assignment p_assignment)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_assignment);
			p_assignment.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_4, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: post-increment-expression

		//

		public statement_expression statement_expression_5 (post_increment_expression p_post_increment_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_post_increment_expression);
			p_post_increment_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_5, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: post-decrement-expression

		//

		public statement_expression statement_expression_6 (post_decrement_expression p_post_decrement_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_post_decrement_expression);
			p_post_decrement_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_6, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: pre-increment-expression

		//

		public statement_expression statement_expression_7 (pre_increment_expression p_pre_increment_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_pre_increment_expression);
			p_pre_increment_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_7, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: pre-decrement-expression

		//

		public statement_expression statement_expression_8 (pre_decrement_expression p_pre_decrement_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_pre_decrement_expression);
			p_pre_decrement_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_8, p_statement_expression_ref);
			return p_statement_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// statement-expression: await-expression

		//

		public statement_expression statement_expression_9 (await_expression p_await_expression)
		{
			statement_expression p_statement_expression_ref = new statement_expression(p_await_expression);
			p_await_expression.parent = p_statement_expression_ref;
			Raise_statement_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, statement_expression.production_kind.g_statement_expression_9, p_statement_expression_ref);
			return p_statement_expression_ref;
		}
		#endregion
	};
}
