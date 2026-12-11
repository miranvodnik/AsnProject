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
	// class associated with syntax rule constructor-body
	//

	[DataContract]
	public class	constructor_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-body
		{
			g_constructor_body_1 = 1,	// block

			g_constructor_body_2 = 2,	// '=>' expression ';'

			g_constructor_body_3 = 3,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule constructor-body

		// markers associated with production: constructor-body -> block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};

		// markers associated with production: constructor-body -> '=>' expression ';'

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: constructor-body -> ';'

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-body

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-body

		//
		// Constructor associated with the following production(s)
		// constructor-body -> block

		//

		public constructor_body (block p_block) : base ((uint) ProductionID._constructor_body_ID, (uint) production_kind.g_constructor_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// constructor-body -> '=>' expression ';'

		//

		public constructor_body (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._constructor_body_ID, (uint) production_kind.g_constructor_body_2)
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
		// constructor-body -> ';'

		//

		public constructor_body (SyntaxTreeToken p_token) : base ((uint) ProductionID._constructor_body_ID, (uint) production_kind.g_constructor_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public constructor_body () { }

		// Copy constructor

		public constructor_body (constructor_body p_constructor_body) : base (p_constructor_body.id, p_constructor_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_body.appInfo;
			switch ((production_kind) p_constructor_body.kind)
			{
				case production_kind.g_constructor_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_constructor_body.m_block != null) ? new block (p_constructor_body.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_constructor_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_constructor_body.m_lambda_op != null) ? new SyntaxTreeToken (p_constructor_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_expression = (p_constructor_body.m_expression != null) ? new expression (p_constructor_body.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_constructor_body.m_semicolon != null) ? new SyntaxTreeToken (p_constructor_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_constructor_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_constructor_body.m_semicolon != null) ? new SyntaxTreeToken (p_constructor_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_body (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_block?.Dispose ();
			m_lambda_op?.Dispose ();
			m_expression?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-body

		// Content changing function(s) associated with production(s) of syntax rule constructor-body

		//
		// Content changing function associated with following production(s)
		// constructor-body -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constructor-body -> '=>' expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// constructor-body -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-body
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_lambda_op != null) && m_lambda_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-body

		//
		// emit production tree node associated with any production of syntax rule constructor-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_body_1:
					// emit syntax tree node associated with production
					// constructor-body: block

					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_constructor_body_2:
					// emit syntax tree node associated with production
					// constructor-body: '=>' expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_constructor_body_3:
					// emit syntax tree node associated with production
					// constructor-body: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_body_1:
					// emit syntax tree node associated with production
					// constructor-body: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_constructor_body_2:
					// emit syntax tree node associated with production
					// constructor-body: '=>' expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_constructor_body_3:
					// emit syntax tree node associated with production
					// constructor-body: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_body.production_kind kind = (constructor_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_body.production_kind.g_constructor_body_1:
					// traverse syntax tree node associated with production
					// constructor-body: block

						m_block.Visit (visitor, appData);
				break;
				case constructor_body.production_kind.g_constructor_body_2:
					// traverse syntax tree node associated with production
					// constructor-body: '=>' expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case constructor_body.production_kind.g_constructor_body_3:
					// traverse syntax tree node associated with production
					// constructor-body: ';'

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
			m_expression?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-body
		//

		public void _init ()
		{
			m_block = null;
			m_lambda_op = null;
			m_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-body

		// counter of all nodes associated with syntax rule constructor-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-body
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-body

		// delegate function (callback) prototype associated with syntax rule constructor-body
		public delegate bool constructor_body_Callback (SyntaxTreeCallbackReason reason, constructor_body.production_kind kind, constructor_body p_constructor_body);

		// event associated with syntax rule constructor-body
		public event constructor_body_Callback constructor_body_Event;

		// event trigger associated with syntax rule constructor-body
		public bool Raise_constructor_body_Event (SyntaxTreeCallbackReason reason, constructor_body.production_kind kind, constructor_body p_constructor_body)
		{
			bool? status = constructor_body_Event?.Invoke (reason, kind, p_constructor_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-body
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-body
		//

		public void Traverse (constructor_body p_constructor_body)
		{
			if (p_constructor_body.isLocked())
				return;
			p_constructor_body.dolock();
			constructor_body.production_kind kind = (constructor_body.production_kind) p_constructor_body.kind;
			p_constructor_body.turn_reset ();
			if (Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_body))
			switch (kind)
			{
				case constructor_body.production_kind.g_constructor_body_1:
					// traverse syntax tree node associated with production
					// constructor-body: block

					if (Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_body))
						Traverse (p_constructor_body.m_block);
					p_constructor_body.turn_inc ();
					Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_body);
				break;
				case constructor_body.production_kind.g_constructor_body_2:
					// traverse syntax tree node associated with production
					// constructor-body: '=>' expression ';'

					if (Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_body))
						Traverse (p_constructor_body.m_expression);
					p_constructor_body.turn_inc ();
					Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_body);
				break;
				case constructor_body.production_kind.g_constructor_body_3:
					// traverse syntax tree node associated with production
					// constructor-body: ';'

				break;
			}
			Raise_constructor_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_body);
			p_constructor_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-body
		//

		public void TraverseCommon (constructor_body p_constructor_body)
		{
			constructor_body.production_kind kind = (constructor_body.production_kind) p_constructor_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_body))
			switch (kind)
			{
				case constructor_body.production_kind.g_constructor_body_1:
					// traverse syntax tree node associated with production
					// constructor-body: block

						TraverseCommon (p_constructor_body.m_block);
				break;
				case constructor_body.production_kind.g_constructor_body_2:
					// traverse syntax tree node associated with production
					// constructor-body: '=>' expression ';'

						TraverseCommon (p_constructor_body.m_lambda_op);
						TraverseCommon (p_constructor_body.m_expression);
						TraverseCommon (p_constructor_body.m_semicolon);
				break;
				case constructor_body.production_kind.g_constructor_body_3:
					// traverse syntax tree node associated with production
					// constructor-body: ';'

						TraverseCommon (p_constructor_body.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-body

		//
		// create syntax tree node associated with production
		// constructor-body: block

		//

		public constructor_body constructor_body_1 (block p_block)
		{
			constructor_body p_constructor_body_ref = new constructor_body(p_block);
			p_block.parent = p_constructor_body_ref;
			Raise_constructor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_body.production_kind.g_constructor_body_1, p_constructor_body_ref);
			return p_constructor_body_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-body: '=>' expression ';'

		//

		public constructor_body constructor_body_2 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			constructor_body p_constructor_body_ref = new constructor_body(p_token, p_expression, p_token_1);
			p_token.parent = p_constructor_body_ref;
			p_expression.parent = p_constructor_body_ref;
			p_token_1.parent = p_constructor_body_ref;
			Raise_constructor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_body.production_kind.g_constructor_body_2, p_constructor_body_ref);
			return p_constructor_body_ref;
		}

		//
		// create syntax tree node associated with production
		// constructor-body: ';'

		//

		public constructor_body constructor_body_3 (SyntaxTreeToken p_token)
		{
			constructor_body p_constructor_body_ref = new constructor_body(p_token);
			p_token.parent = p_constructor_body_ref;
			Raise_constructor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_body.production_kind.g_constructor_body_3, p_constructor_body_ref);
			return p_constructor_body_ref;
		}
		#endregion
	};
}
