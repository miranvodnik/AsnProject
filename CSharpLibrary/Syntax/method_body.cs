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
	// class associated with syntax rule method-body
	//

	[DataContract]
	public class	method_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule method-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule method-body
		{
			g_method_body_1 = 1,	// block

			g_method_body_2 = 2,	// '=>' null-conditional-invocation-expression ';'

			g_method_body_3 = 3,	// '=>' expression ';'

			g_method_body_4 = 4,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule method-body

		// markers associated with production: method-body -> block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};

		// markers associated with production: method-body -> '=>' null-conditional-invocation-expression ';'

		public enum production_marker_2 : ushort
		{
			m_null_conditional_invocation_expression,
			final
		};

		// markers associated with production: method-body -> '=>' expression ';'

		public enum production_marker_3 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: method-body -> ';'

		public enum production_marker_4 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule method-body

		// Constructor declaration(s) associated with production(s) of syntax rule method-body

		//
		// Constructor associated with the following production(s)
		// method-body -> block

		//

		public method_body (block p_block) : base ((uint) ProductionID._method_body_ID, (uint) production_kind.g_method_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// method-body -> '=>' null-conditional-invocation-expression ';'

		//

		public method_body (SyntaxTreeToken p_token, null_conditional_invocation_expression p_null_conditional_invocation_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._method_body_ID, (uint) production_kind.g_method_body_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lambda_op = p_token;
			children[1] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
			children[2] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// method-body -> '=>' expression ';'

		//

		public method_body (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._method_body_ID, (uint) production_kind.g_method_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lambda_op = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_semicolon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// method-body -> ';'

		//

		public method_body (SyntaxTreeToken p_token) : base ((uint) ProductionID._method_body_ID, (uint) production_kind.g_method_body_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public method_body () { }

		// Copy constructor

		public method_body (method_body p_method_body) : base (p_method_body.id, p_method_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_method_body.appInfo;
			switch ((production_kind) p_method_body.kind)
			{
				case production_kind.g_method_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_method_body.m_block != null) ? new block (p_method_body.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_method_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_method_body.m_lambda_op != null) ? new SyntaxTreeToken (p_method_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_null_conditional_invocation_expression = (p_method_body.m_null_conditional_invocation_expression != null) ? new null_conditional_invocation_expression (p_method_body.m_null_conditional_invocation_expression) : null) != null) m_null_conditional_invocation_expression.parent = this;
					if ((children [2] = m_semicolon = (p_method_body.m_semicolon != null) ? new SyntaxTreeToken (p_method_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_method_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_method_body.m_lambda_op != null) ? new SyntaxTreeToken (p_method_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_expression = (p_method_body.m_expression != null) ? new expression (p_method_body.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_method_body.m_semicolon != null) ? new SyntaxTreeToken (p_method_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_method_body_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_method_body.m_semicolon != null) ? new SyntaxTreeToken (p_method_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "method_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new method_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_block?.Dispose ();
			m_lambda_op?.Dispose ();
			m_null_conditional_invocation_expression?.Dispose ();
			m_semicolon?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule method-body

		// Content changing function(s) associated with production(s) of syntax rule method-body

		//
		// Content changing function associated with following production(s)
		// method-body -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// method-body -> '=>' null-conditional-invocation-expression ';'

		//

		public void change(SyntaxTreeToken p_token, null_conditional_invocation_expression p_null_conditional_invocation_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_null_conditional_invocation_expression = p_null_conditional_invocation_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// method-body -> '=>' expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// method-body -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_method_body_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule method-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_null_conditional_invocation_expression != null) && m_null_conditional_invocation_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule method-body

		//
		// emit production tree node associated with any production of syntax rule method-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_method_body_1:
					// emit syntax tree node associated with production
					// method-body: block

					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_method_body_2:
					// emit syntax tree node associated with production
					// method-body: '=>' null-conditional-invocation-expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_null_conditional_invocation_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_method_body_3:
					// emit syntax tree node associated with production
					// method-body: '=>' expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_method_body_4:
					// emit syntax tree node associated with production
					// method-body: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule method-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "method_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_method_body_1:
					// emit syntax tree node associated with production
					// method-body: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_method_body_2:
					// emit syntax tree node associated with production
					// method-body: '=>' null-conditional-invocation-expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_null_conditional_invocation_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_method_body_3:
					// emit syntax tree node associated with production
					// method-body: '=>' expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_method_body_4:
					// emit syntax tree node associated with production
					// method-body: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule method-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule method-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			method_body.production_kind kind = (method_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case method_body.production_kind.g_method_body_1:
					// traverse syntax tree node associated with production
					// method-body: block

						m_block.Visit (visitor, appData);
				break;
				case method_body.production_kind.g_method_body_2:
					// traverse syntax tree node associated with production
					// method-body: '=>' null-conditional-invocation-expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_null_conditional_invocation_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case method_body.production_kind.g_method_body_3:
					// traverse syntax tree node associated with production
					// method-body: '=>' expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case method_body.production_kind.g_method_body_4:
					// traverse syntax tree node associated with production
					// method-body: ';'

						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_block?.reparent (this);
			m_lambda_op?.reparent (this);
			m_null_conditional_invocation_expression?.reparent (this);
			m_semicolon?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule method-body
		//

		public void _init ()
		{
			m_block = null;
			m_lambda_op = null;
			m_null_conditional_invocation_expression = null;
			m_semicolon = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule method-body

		// counter of all nodes associated with syntax rule method-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule method-body
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_null_conditional_invocation_expression")] public null_conditional_invocation_expression m_null_conditional_invocation_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule method-body

		// delegate function (callback) prototype associated with syntax rule method-body
		public delegate bool method_body_Callback (SyntaxTreeCallbackReason reason, method_body.production_kind kind, method_body p_method_body);

		// event associated with syntax rule method-body
		public event method_body_Callback method_body_Event;

		// event trigger associated with syntax rule method-body
		public bool Raise_method_body_Event (SyntaxTreeCallbackReason reason, method_body.production_kind kind, method_body p_method_body)
		{
			bool? status = method_body_Event?.Invoke (reason, kind, p_method_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule method-body
		//
		// traverse syntax tree node associated with any production of syntax rule method-body
		//

		public void Traverse (method_body p_method_body)
		{
			if (p_method_body.isLocked())
				return;
			p_method_body.dolock();
			method_body.production_kind kind = (method_body.production_kind) p_method_body.kind;
			p_method_body.turn_reset ();
			if (Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_method_body))
			switch (kind)
			{
				case method_body.production_kind.g_method_body_1:
					// traverse syntax tree node associated with production
					// method-body: block

					if (Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body))
						Traverse (p_method_body.m_block);
					p_method_body.turn_inc ();
					Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body);
				break;
				case method_body.production_kind.g_method_body_2:
					// traverse syntax tree node associated with production
					// method-body: '=>' null-conditional-invocation-expression ';'

					if (Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body))
						Traverse (p_method_body.m_null_conditional_invocation_expression);
					p_method_body.turn_inc ();
					Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body);
				break;
				case method_body.production_kind.g_method_body_3:
					// traverse syntax tree node associated with production
					// method-body: '=>' expression ';'

					if (Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body))
						Traverse (p_method_body.m_expression);
					p_method_body.turn_inc ();
					Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_method_body);
				break;
				case method_body.production_kind.g_method_body_4:
					// traverse syntax tree node associated with production
					// method-body: ';'

				break;
			}
			Raise_method_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_method_body);
			p_method_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule method-body
		//

		public void TraverseCommon (method_body p_method_body)
		{
			method_body.production_kind kind = (method_body.production_kind) p_method_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_method_body))
			switch (kind)
			{
				case method_body.production_kind.g_method_body_1:
					// traverse syntax tree node associated with production
					// method-body: block

						TraverseCommon (p_method_body.m_block);
				break;
				case method_body.production_kind.g_method_body_2:
					// traverse syntax tree node associated with production
					// method-body: '=>' null-conditional-invocation-expression ';'

						TraverseCommon (p_method_body.m_lambda_op);
						TraverseCommon (p_method_body.m_null_conditional_invocation_expression);
						TraverseCommon (p_method_body.m_semicolon);
				break;
				case method_body.production_kind.g_method_body_3:
					// traverse syntax tree node associated with production
					// method-body: '=>' expression ';'

						TraverseCommon (p_method_body.m_lambda_op);
						TraverseCommon (p_method_body.m_expression);
						TraverseCommon (p_method_body.m_semicolon);
				break;
				case method_body.production_kind.g_method_body_4:
					// traverse syntax tree node associated with production
					// method-body: ';'

						TraverseCommon (p_method_body.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_method_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule method-body

		//
		// create syntax tree node associated with production
		// method-body: block

		//

		public method_body method_body_1 (block p_block)
		{
			method_body p_method_body_ref = new method_body(p_block);
			p_block.parent = p_method_body_ref;
			Raise_method_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_body.production_kind.g_method_body_1, p_method_body_ref);
			return p_method_body_ref;
		}

		//
		// create syntax tree node associated with production
		// method-body: '=>' null-conditional-invocation-expression ';'

		//

		public method_body method_body_2 (SyntaxTreeToken p_token, null_conditional_invocation_expression p_null_conditional_invocation_expression, SyntaxTreeToken p_token_1)
		{
			method_body p_method_body_ref = new method_body(p_token, p_null_conditional_invocation_expression, p_token_1);
			p_token.parent = p_method_body_ref;
			p_null_conditional_invocation_expression.parent = p_method_body_ref;
			p_token_1.parent = p_method_body_ref;
			Raise_method_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_body.production_kind.g_method_body_2, p_method_body_ref);
			return p_method_body_ref;
		}

		//
		// create syntax tree node associated with production
		// method-body: '=>' expression ';'

		//

		public method_body method_body_3 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			method_body p_method_body_ref = new method_body(p_token, p_expression, p_token_1);
			p_token.parent = p_method_body_ref;
			p_expression.parent = p_method_body_ref;
			p_token_1.parent = p_method_body_ref;
			Raise_method_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_body.production_kind.g_method_body_3, p_method_body_ref);
			return p_method_body_ref;
		}

		//
		// create syntax tree node associated with production
		// method-body: ';'

		//

		public method_body method_body_4 (SyntaxTreeToken p_token)
		{
			method_body p_method_body_ref = new method_body(p_token);
			p_token.parent = p_method_body_ref;
			Raise_method_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, method_body.production_kind.g_method_body_4, p_method_body_ref);
			return p_method_body_ref;
		}
		#endregion
	};
}
