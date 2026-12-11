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
	// class associated with syntax rule accessor-body
	//

	[DataContract]
	public class	accessor_body : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule accessor-body
		public enum production_kind : ushort	// enumerated production(s) of syntax rule accessor-body
		{
			g_accessor_body_1 = 1,	// block

			g_accessor_body_2 = 2,	// '=>' expression ';'

			g_accessor_body_3 = 3,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule accessor-body

		// markers associated with production: accessor-body -> block

		public enum production_marker_1 : ushort
		{
			m_block,
			final
		};

		// markers associated with production: accessor-body -> '=>' expression ';'

		public enum production_marker_2 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: accessor-body -> ';'

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule accessor-body

		// Constructor declaration(s) associated with production(s) of syntax rule accessor-body

		//
		// Constructor associated with the following production(s)
		// accessor-body -> block

		//

		public accessor_body (block p_block) : base ((uint) ProductionID._accessor_body_ID, (uint) production_kind.g_accessor_body_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_block = p_block;
		}

		//
		// Constructor associated with the following production(s)
		// accessor-body -> '=>' expression ';'

		//

		public accessor_body (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._accessor_body_ID, (uint) production_kind.g_accessor_body_2)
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
		// accessor-body -> ';'

		//

		public accessor_body (SyntaxTreeToken p_token) : base ((uint) ProductionID._accessor_body_ID, (uint) production_kind.g_accessor_body_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public accessor_body () { }

		// Copy constructor

		public accessor_body (accessor_body p_accessor_body) : base (p_accessor_body.id, p_accessor_body.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_accessor_body.appInfo;
			switch ((production_kind) p_accessor_body.kind)
			{
				case production_kind.g_accessor_body_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_block = (p_accessor_body.m_block != null) ? new block (p_accessor_body.m_block) : null) != null) m_block.parent = this;
					break;
				case production_kind.g_accessor_body_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lambda_op = (p_accessor_body.m_lambda_op != null) ? new SyntaxTreeToken (p_accessor_body.m_lambda_op) : null) != null) m_lambda_op.parent = this;
					if ((children [1] = m_expression = (p_accessor_body.m_expression != null) ? new expression (p_accessor_body.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_semicolon = (p_accessor_body.m_semicolon != null) ? new SyntaxTreeToken (p_accessor_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_accessor_body_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_accessor_body.m_semicolon != null) ? new SyntaxTreeToken (p_accessor_body.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "accessor_body" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new accessor_body (this); }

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
		#region Content changing and inclusion checking methods associated with the syntax rule accessor-body

		// Content changing function(s) associated with production(s) of syntax rule accessor-body

		//
		// Content changing function associated with following production(s)
		// accessor-body -> block

		//

		public void change(block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_body_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_block = p_block;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// accessor-body -> '=>' expression ';'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_body_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lambda_op = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// accessor-body -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_accessor_body_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule accessor-body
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
		#region Syntax tree emit methods associated with the syntax rule accessor-body

		//
		// emit production tree node associated with any production of syntax rule accessor-body
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_accessor_body_1:
					// emit syntax tree node associated with production
					// accessor-body: block

					s += m_block.Emit (depth - 1);
				break;
				case production_kind.g_accessor_body_2:
					// emit syntax tree node associated with production
					// accessor-body: '=>' expression ';'

					s += m_lambda_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_accessor_body_3:
					// emit syntax tree node associated with production
					// accessor-body: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule accessor-body
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "accessor_body (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_accessor_body_1:
					// emit syntax tree node associated with production
					// accessor-body: block

					s += m_block.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_accessor_body_2:
					// emit syntax tree node associated with production
					// accessor-body: '=>' expression ';'

					s += "lambda_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_accessor_body_3:
					// emit syntax tree node associated with production
					// accessor-body: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule accessor-body

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-body with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			accessor_body.production_kind kind = (accessor_body.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case accessor_body.production_kind.g_accessor_body_1:
					// traverse syntax tree node associated with production
					// accessor-body: block

						m_block.Visit (visitor, appData);
				break;
				case accessor_body.production_kind.g_accessor_body_2:
					// traverse syntax tree node associated with production
					// accessor-body: '=>' expression ';'

						m_lambda_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case accessor_body.production_kind.g_accessor_body_3:
					// traverse syntax tree node associated with production
					// accessor-body: ';'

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
		// initialize object associated with syntax rule accessor-body
		//

		public void _init ()
		{
			m_block = null;
			m_lambda_op = null;
			m_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule accessor-body

		// counter of all nodes associated with syntax rule accessor-body
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule accessor-body
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_lambda_op")] public SyntaxTreeToken m_lambda_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule accessor-body

		// delegate function (callback) prototype associated with syntax rule accessor-body
		public delegate bool accessor_body_Callback (SyntaxTreeCallbackReason reason, accessor_body.production_kind kind, accessor_body p_accessor_body);

		// event associated with syntax rule accessor-body
		public event accessor_body_Callback accessor_body_Event;

		// event trigger associated with syntax rule accessor-body
		public bool Raise_accessor_body_Event (SyntaxTreeCallbackReason reason, accessor_body.production_kind kind, accessor_body p_accessor_body)
		{
			bool? status = accessor_body_Event?.Invoke (reason, kind, p_accessor_body);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule accessor-body
		//
		// traverse syntax tree node associated with any production of syntax rule accessor-body
		//

		public void Traverse (accessor_body p_accessor_body)
		{
			if (p_accessor_body.isLocked())
				return;
			p_accessor_body.dolock();
			accessor_body.production_kind kind = (accessor_body.production_kind) p_accessor_body.kind;
			p_accessor_body.turn_reset ();
			if (Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_accessor_body))
			switch (kind)
			{
				case accessor_body.production_kind.g_accessor_body_1:
					// traverse syntax tree node associated with production
					// accessor-body: block

					if (Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_body))
						Traverse (p_accessor_body.m_block);
					p_accessor_body.turn_inc ();
					Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_body);
				break;
				case accessor_body.production_kind.g_accessor_body_2:
					// traverse syntax tree node associated with production
					// accessor-body: '=>' expression ';'

					if (Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_body))
						Traverse (p_accessor_body.m_expression);
					p_accessor_body.turn_inc ();
					Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_accessor_body);
				break;
				case accessor_body.production_kind.g_accessor_body_3:
					// traverse syntax tree node associated with production
					// accessor-body: ';'

				break;
			}
			Raise_accessor_body_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_accessor_body);
			p_accessor_body.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule accessor-body
		//

		public void TraverseCommon (accessor_body p_accessor_body)
		{
			accessor_body.production_kind kind = (accessor_body.production_kind) p_accessor_body.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_accessor_body))
			switch (kind)
			{
				case accessor_body.production_kind.g_accessor_body_1:
					// traverse syntax tree node associated with production
					// accessor-body: block

						TraverseCommon (p_accessor_body.m_block);
				break;
				case accessor_body.production_kind.g_accessor_body_2:
					// traverse syntax tree node associated with production
					// accessor-body: '=>' expression ';'

						TraverseCommon (p_accessor_body.m_lambda_op);
						TraverseCommon (p_accessor_body.m_expression);
						TraverseCommon (p_accessor_body.m_semicolon);
				break;
				case accessor_body.production_kind.g_accessor_body_3:
					// traverse syntax tree node associated with production
					// accessor-body: ';'

						TraverseCommon (p_accessor_body.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_accessor_body);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule accessor-body

		//
		// create syntax tree node associated with production
		// accessor-body: block

		//

		public accessor_body accessor_body_1 (block p_block)
		{
			accessor_body p_accessor_body_ref = new accessor_body(p_block);
			p_block.parent = p_accessor_body_ref;
			Raise_accessor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_body.production_kind.g_accessor_body_1, p_accessor_body_ref);
			return p_accessor_body_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-body: '=>' expression ';'

		//

		public accessor_body accessor_body_2 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			accessor_body p_accessor_body_ref = new accessor_body(p_token, p_expression, p_token_1);
			p_token.parent = p_accessor_body_ref;
			p_expression.parent = p_accessor_body_ref;
			p_token_1.parent = p_accessor_body_ref;
			Raise_accessor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_body.production_kind.g_accessor_body_2, p_accessor_body_ref);
			return p_accessor_body_ref;
		}

		//
		// create syntax tree node associated with production
		// accessor-body: ';'

		//

		public accessor_body accessor_body_3 (SyntaxTreeToken p_token)
		{
			accessor_body p_accessor_body_ref = new accessor_body(p_token);
			p_token.parent = p_accessor_body_ref;
			Raise_accessor_body_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, accessor_body.production_kind.g_accessor_body_3, p_accessor_body_ref);
			return p_accessor_body_ref;
		}
		#endregion
	};
}
