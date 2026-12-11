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
	// class associated with syntax rule anonymous-function-body
	//

	[DataContract]
	public class	anonymous_function_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule anonymous-function-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule anonymous-function-body
		{
			g_anonymous_function_body_1 = 1,	// null-conditional-invocation-expression

			g_anonymous_function_body_2 = 2,	// expression

			g_anonymous_function_body_3 = 3,	// ref variable-reference

			g_anonymous_function_body_4 = 4,	// block

		};
		#endregion
		#region production markers associated with the syntax rule anonymous-function-body

		// markers associated with production: anonymous-function-body -> null-conditional-invocation-expression

		public enum production_marker_1 : ushort
		{
			m_null_conditional_invocation_expression,
			final
		};

		// markers associated with production: anonymous-function-body -> expression

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: anonymous-function-body -> ref variable-reference

		public enum production_marker_3 : ushort
		{
			m_variable_reference,
			final
		};

		// markers associated with production: anonymous-function-body -> block

		public enum production_marker_4 : ushort
		{
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule anonymous-function-body

		// Constructor declaration(s) associated with production(s) of syntax rule anonymous-function-body

		//
		// Constructor associated with the following production(s)
		// anonymous-function-body -> null-conditional-invocation-expression

		//

		public anonymous_function_body (null_conditional_invocation_expression p_null_conditional_invocation_expression) : base ((uint) ProductionID._anonymous_function_body_ID, (uint) production_kind.g_anonymous_function_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
		}

		//
		// Constructor associated with the following production(s)
		// anonymous-function-body -> expression

		//

		public anonymous_function_body (expression p_expression) : base ((uint) ProductionID._anonymous_function_body_ID, (uint) production_kind.g_anonymous_function_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		//
		// Constructor associated with the following production(s)
		// anonymous-function-body -> ref variable-reference

		//

		public anonymous_function_body (SyntaxTreeToken p_token, variable_reference p_variable_reference) : base ((uint) ProductionID._anonymous_function_body_ID, (uint) production_kind.g_anonymous_function_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_ref = p_token;
			children[1] = m_variable_reference = p_variable_reference;
		}

		//
		// Constructor associated with the following production(s)
		// anonymous-function-body -> block

		//

		public anonymous_function_body (block p_block) : base ((uint) ProductionID._anonymous_function_body_ID, (uint) production_kind.g_anonymous_function_body_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		public anonymous_function_body () { }

		// Copy constructor

		public anonymous_function_body (anonymous_function_body p_anonymous_function_body) : base (p_anonymous_function_body.id, p_anonymous_function_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_anonymous_function_body.appInfo;
			switch ((production_kind) p_anonymous_function_body.kind)
			{
				case production_kind.g_anonymous_function_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_conditional_invocation_expression = (p_anonymous_function_body.m_null_conditional_invocation_expression != null) ? new null_conditional_invocation_expression (p_anonymous_function_body.m_null_conditional_invocation_expression) : null) != null) m_null_conditional_invocation_expression.parent = this;
					break;
				case production_kind.g_anonymous_function_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_anonymous_function_body.m_expression != null) ? new expression (p_anonymous_function_body.m_expression) : null) != null) m_expression.parent = this;
					break;
				case production_kind.g_anonymous_function_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_ref = (p_anonymous_function_body.m_ref != null) ? new SyntaxTreeToken (p_anonymous_function_body.m_ref) : null) != null) m_ref.parent = this;
					if ((children [1] = m_variable_reference = (p_anonymous_function_body.m_variable_reference != null) ? new variable_reference (p_anonymous_function_body.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					break;
				case production_kind.g_anonymous_function_body_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_anonymous_function_body.m_block != null) ? new block (p_anonymous_function_body.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "anonymous_function_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new anonymous_function_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_null_conditional_invocation_expression?.Dispose ();
			m_expression?.Dispose ();
			m_ref?.Dispose ();
			m_variable_reference?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule anonymous-function-body

		// Content changing function(s) associated with production(s) of syntax rule anonymous-function-body

		//
		// Content changing function associated with following production(s)
		// anonymous-function-body -> null-conditional-invocation-expression

		//

		public void change(null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// anonymous-function-body -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// anonymous-function-body -> ref variable-reference

		//

		public void change(SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_ref = p_token;
			children [1] = m_variable_reference = p_variable_reference;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// anonymous-function-body -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_body_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule anonymous-function-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_null_conditional_invocation_expression != null) && m_null_conditional_invocation_expression.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule anonymous-function-body

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_anonymous_function_body_1:
					// emit syntax tree node associated with production
					// anonymous-function-body: null-conditional-invocation-expression

					s += m_null_conditional_invocation_expression.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_2:
					// emit syntax tree node associated with production
					// anonymous-function-body: expression

					s += m_expression.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_3:
					// emit syntax tree node associated with production
					// anonymous-function-body: ref variable-reference

					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_4:
					// emit syntax tree node associated with production
					// anonymous-function-body: block

					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "anonymous_function_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_anonymous_function_body_1:
					// emit syntax tree node associated with production
					// anonymous-function-body: null-conditional-invocation-expression

					s += m_null_conditional_invocation_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_2:
					// emit syntax tree node associated with production
					// anonymous-function-body: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_3:
					// emit syntax tree node associated with production
					// anonymous-function-body: ref variable-reference

					s += "ref";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_anonymous_function_body_4:
					// emit syntax tree node associated with production
					// anonymous-function-body: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule anonymous-function-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			anonymous_function_body.production_kind kind = (anonymous_function_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case anonymous_function_body.production_kind.g_anonymous_function_body_1:
					// traverse syntax tree node associated with production
					// anonymous-function-body: null-conditional-invocation-expression

						m_null_conditional_invocation_expression.Visit (visitor, appData);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_2:
					// traverse syntax tree node associated with production
					// anonymous-function-body: expression

						m_expression.Visit (visitor, appData);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_3:
					// traverse syntax tree node associated with production
					// anonymous-function-body: ref variable-reference

						m_ref.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_4:
					// traverse syntax tree node associated with production
					// anonymous-function-body: block

						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_null_conditional_invocation_expression?.reparent (this);
			m_expression?.reparent (this);
			m_ref?.reparent (this);
			m_variable_reference?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule anonymous-function-body
		//

		public void _init ()
		{
			m_null_conditional_invocation_expression = null;
			m_expression = null;
			m_ref = null;
			m_variable_reference = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule anonymous-function-body

		// counter of all nodes associated with syntax rule anonymous-function-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule anonymous-function-body
		[DataMember (Name = "m_null_conditional_invocation_expression")] public null_conditional_invocation_expression m_null_conditional_invocation_expression { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule anonymous-function-body

		// delegate function (callback) prototype associated with syntax rule anonymous-function-body
		public delegate bool anonymous_function_body_Callback (SyntaxTreeCallbackReason reason, anonymous_function_body.production_kind kind, anonymous_function_body p_anonymous_function_body);

		// event associated with syntax rule anonymous-function-body
		public event anonymous_function_body_Callback anonymous_function_body_Event;

		// event trigger associated with syntax rule anonymous-function-body
		public bool Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason reason, anonymous_function_body.production_kind kind, anonymous_function_body p_anonymous_function_body)
		{
			bool? status = anonymous_function_body_Event?.Invoke (reason, kind, p_anonymous_function_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule anonymous-function-body
		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-body
		//

		public void Traverse (anonymous_function_body p_anonymous_function_body)
		{
			if (p_anonymous_function_body.isLocked())
				return;
			p_anonymous_function_body.dolock();
			anonymous_function_body.production_kind kind = (anonymous_function_body.production_kind) p_anonymous_function_body.kind;
			p_anonymous_function_body.turn_reset ();
			if (Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_anonymous_function_body))
			switch (kind)
			{
				case anonymous_function_body.production_kind.g_anonymous_function_body_1:
					// traverse syntax tree node associated with production
					// anonymous-function-body: null-conditional-invocation-expression

					if (Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body))
						Traverse (p_anonymous_function_body.m_null_conditional_invocation_expression);
					p_anonymous_function_body.turn_inc ();
					Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_2:
					// traverse syntax tree node associated with production
					// anonymous-function-body: expression

					if (Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body))
						Traverse (p_anonymous_function_body.m_expression);
					p_anonymous_function_body.turn_inc ();
					Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_3:
					// traverse syntax tree node associated with production
					// anonymous-function-body: ref variable-reference

					if (Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body))
						Traverse (p_anonymous_function_body.m_variable_reference);
					p_anonymous_function_body.turn_inc ();
					Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_4:
					// traverse syntax tree node associated with production
					// anonymous-function-body: block

					if (Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body))
						Traverse (p_anonymous_function_body.m_block);
					p_anonymous_function_body.turn_inc ();
					Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_body);
				break;
			}
			Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_anonymous_function_body);
			p_anonymous_function_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-body
		//

		public void TraverseCommon (anonymous_function_body p_anonymous_function_body)
		{
			anonymous_function_body.production_kind kind = (anonymous_function_body.production_kind) p_anonymous_function_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_anonymous_function_body))
			switch (kind)
			{
				case anonymous_function_body.production_kind.g_anonymous_function_body_1:
					// traverse syntax tree node associated with production
					// anonymous-function-body: null-conditional-invocation-expression

						TraverseCommon (p_anonymous_function_body.m_null_conditional_invocation_expression);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_2:
					// traverse syntax tree node associated with production
					// anonymous-function-body: expression

						TraverseCommon (p_anonymous_function_body.m_expression);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_3:
					// traverse syntax tree node associated with production
					// anonymous-function-body: ref variable-reference

						TraverseCommon (p_anonymous_function_body.m_ref);
						TraverseCommon (p_anonymous_function_body.m_variable_reference);
				break;
				case anonymous_function_body.production_kind.g_anonymous_function_body_4:
					// traverse syntax tree node associated with production
					// anonymous-function-body: block

						TraverseCommon (p_anonymous_function_body.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_anonymous_function_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule anonymous-function-body

		//
		// create syntax tree node associated with production
		// anonymous-function-body: null-conditional-invocation-expression

		//

		public anonymous_function_body anonymous_function_body_1 (null_conditional_invocation_expression p_null_conditional_invocation_expression)
		{
			anonymous_function_body p_anonymous_function_body_ref = new anonymous_function_body(p_null_conditional_invocation_expression);
			p_null_conditional_invocation_expression.parent = p_anonymous_function_body_ref;
			Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_body.production_kind.g_anonymous_function_body_1, p_anonymous_function_body_ref);
			return p_anonymous_function_body_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-body: expression

		//

		public anonymous_function_body anonymous_function_body_2 (expression p_expression)
		{
			anonymous_function_body p_anonymous_function_body_ref = new anonymous_function_body(p_expression);
			p_expression.parent = p_anonymous_function_body_ref;
			Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_body.production_kind.g_anonymous_function_body_2, p_anonymous_function_body_ref);
			return p_anonymous_function_body_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-body: ref variable-reference

		//

		public anonymous_function_body anonymous_function_body_3 (SyntaxTreeToken p_token, variable_reference p_variable_reference)
		{
			anonymous_function_body p_anonymous_function_body_ref = new anonymous_function_body(p_token, p_variable_reference);
			p_token.parent = p_anonymous_function_body_ref;
			p_variable_reference.parent = p_anonymous_function_body_ref;
			Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_body.production_kind.g_anonymous_function_body_3, p_anonymous_function_body_ref);
			return p_anonymous_function_body_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-body: block

		//

		public anonymous_function_body anonymous_function_body_4 (block p_block)
		{
			anonymous_function_body p_anonymous_function_body_ref = new anonymous_function_body(p_block);
			p_block.parent = p_anonymous_function_body_ref;
			Raise_anonymous_function_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_body.production_kind.g_anonymous_function_body_4, p_anonymous_function_body_ref);
			return p_anonymous_function_body_ref;
		}
		#endregion
	};
}
