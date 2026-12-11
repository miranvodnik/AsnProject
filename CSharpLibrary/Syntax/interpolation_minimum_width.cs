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
	// class associated with syntax rule interpolation-minimum-width
	//

	[DataContract]
	public class	interpolation_minimum_width : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interpolation-minimum-width
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interpolation-minimum-width
		{
			g_interpolation_minimum_width_1 = 1,	// ',' constant-expression

		};
		#endregion
		#region production markers associated with the syntax rule interpolation-minimum-width

		// markers associated with production: interpolation-minimum-width -> ',' constant-expression

		public enum production_marker_1 : ushort
		{
			m_constant_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interpolation-minimum-width

		// Constructor declaration(s) associated with production(s) of syntax rule interpolation-minimum-width

		//
		// Constructor associated with the following production(s)
		// interpolation-minimum-width -> ',' constant-expression

		//

		public interpolation_minimum_width (SyntaxTreeToken p_token, constant_expression p_constant_expression) : base ((uint) ProductionID._interpolation_minimum_width_ID, (uint) production_kind.g_interpolation_minimum_width_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_comma = p_token;
			children[1] = m_constant_expression = p_constant_expression;
		}

		public interpolation_minimum_width () { }

		// Copy constructor

		public interpolation_minimum_width (interpolation_minimum_width p_interpolation_minimum_width) : base (p_interpolation_minimum_width.id, p_interpolation_minimum_width.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interpolation_minimum_width.appInfo;
			switch ((production_kind) p_interpolation_minimum_width.kind)
			{
				case production_kind.g_interpolation_minimum_width_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_comma = (p_interpolation_minimum_width.m_comma != null) ? new SyntaxTreeToken (p_interpolation_minimum_width.m_comma) : null) != null) m_comma.parent = this;
					if ((children [1] = m_constant_expression = (p_interpolation_minimum_width.m_constant_expression != null) ? new constant_expression (p_interpolation_minimum_width.m_constant_expression) : null) != null) m_constant_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interpolation_minimum_width" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interpolation_minimum_width (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_comma?.Dispose ();
			m_constant_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interpolation-minimum-width

		// Content changing function(s) associated with production(s) of syntax rule interpolation-minimum-width

		//
		// Content changing function associated with following production(s)
		// interpolation-minimum-width -> ',' constant-expression

		//

		public void change(SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolation_minimum_width_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_comma = p_token;
			children [1] = m_constant_expression = p_constant_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interpolation-minimum-width
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				(m_constant_expression != null) && m_constant_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interpolation-minimum-width

		//
		// emit production tree node associated with any production of syntax rule interpolation-minimum-width
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interpolation_minimum_width_1:
					// emit syntax tree node associated with production
					// interpolation-minimum-width: ',' constant-expression

					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_constant_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interpolation-minimum-width
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interpolation_minimum_width (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interpolation_minimum_width_1:
					// emit syntax tree node associated with production
					// interpolation-minimum-width: ',' constant-expression

					s += "comma";
					s += ' ';
					s += m_constant_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interpolation-minimum-width

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interpolation_minimum_width.production_kind kind = (interpolation_minimum_width.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interpolation_minimum_width.production_kind.g_interpolation_minimum_width_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width: ',' constant-expression

						m_comma.Visit (visitor, appData);
						m_constant_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_comma?.reparent (this);
			m_constant_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interpolation-minimum-width
		//

		public void _init ()
		{
			m_comma = null;
			m_constant_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interpolation-minimum-width

		// counter of all nodes associated with syntax rule interpolation-minimum-width
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interpolation-minimum-width
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_constant_expression")] public constant_expression m_constant_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interpolation-minimum-width

		// delegate function (callback) prototype associated with syntax rule interpolation-minimum-width
		public delegate bool interpolation_minimum_width_Callback (SyntaxTreeCallbackReason reason, interpolation_minimum_width.production_kind kind, interpolation_minimum_width p_interpolation_minimum_width);

		// event associated with syntax rule interpolation-minimum-width
		public event interpolation_minimum_width_Callback interpolation_minimum_width_Event;

		// event trigger associated with syntax rule interpolation-minimum-width
		public bool Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason reason, interpolation_minimum_width.production_kind kind, interpolation_minimum_width p_interpolation_minimum_width)
		{
			bool? status = interpolation_minimum_width_Event?.Invoke (reason, kind, p_interpolation_minimum_width);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interpolation-minimum-width
		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width
		//

		public void Traverse (interpolation_minimum_width p_interpolation_minimum_width)
		{
			if (p_interpolation_minimum_width.isLocked())
				return;
			p_interpolation_minimum_width.dolock();
			interpolation_minimum_width.production_kind kind = (interpolation_minimum_width.production_kind) p_interpolation_minimum_width.kind;
			p_interpolation_minimum_width.turn_reset ();
			if (Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interpolation_minimum_width))
			switch (kind)
			{
				case interpolation_minimum_width.production_kind.g_interpolation_minimum_width_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width: ',' constant-expression

					if (Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolation_minimum_width))
						Traverse (p_interpolation_minimum_width.m_constant_expression);
					p_interpolation_minimum_width.turn_inc ();
					Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolation_minimum_width);
				break;
			}
			Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interpolation_minimum_width);
			p_interpolation_minimum_width.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interpolation-minimum-width
		//

		public void TraverseCommon (interpolation_minimum_width p_interpolation_minimum_width)
		{
			interpolation_minimum_width.production_kind kind = (interpolation_minimum_width.production_kind) p_interpolation_minimum_width.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interpolation_minimum_width))
			switch (kind)
			{
				case interpolation_minimum_width.production_kind.g_interpolation_minimum_width_1:
					// traverse syntax tree node associated with production
					// interpolation-minimum-width: ',' constant-expression

						TraverseCommon (p_interpolation_minimum_width.m_comma);
						TraverseCommon (p_interpolation_minimum_width.m_constant_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interpolation_minimum_width);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interpolation-minimum-width

		//
		// create syntax tree node associated with production
		// interpolation-minimum-width: ',' constant-expression

		//

		public interpolation_minimum_width interpolation_minimum_width_1 (SyntaxTreeToken p_token, constant_expression p_constant_expression)
		{
			interpolation_minimum_width p_interpolation_minimum_width_ref = new interpolation_minimum_width(p_token, p_constant_expression);
			p_token.parent = p_interpolation_minimum_width_ref;
			p_constant_expression.parent = p_interpolation_minimum_width_ref;
			Raise_interpolation_minimum_width_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolation_minimum_width.production_kind.g_interpolation_minimum_width_1, p_interpolation_minimum_width_ref);
			return p_interpolation_minimum_width_ref;
		}
		#endregion
	};
}
