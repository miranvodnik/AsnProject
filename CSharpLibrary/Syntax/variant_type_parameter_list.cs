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
	// class associated with syntax rule variant-type-parameter-list
	//

	[DataContract]
	public class	variant_type_parameter_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variant-type-parameter-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variant-type-parameter-list
		{
			g_variant_type_parameter_list_1 = 1,	// '<' variant-type-parameters '>'

		};
		#endregion
		#region production markers associated with the syntax rule variant-type-parameter-list

		// markers associated with production: variant-type-parameter-list -> '<' variant-type-parameters '>'

		public enum production_marker_1 : ushort
		{
			m_variant_type_parameters,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variant-type-parameter-list

		// Constructor declaration(s) associated with production(s) of syntax rule variant-type-parameter-list

		//
		// Constructor associated with the following production(s)
		// variant-type-parameter-list -> '<' variant-type-parameters '>'

		//

		public variant_type_parameter_list (SyntaxTreeToken p_token, variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._variant_type_parameter_list_ID, (uint) production_kind.g_variant_type_parameter_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lt_op = p_token;
			children[1] = m_variant_type_parameters = p_variant_type_parameters;
			children[2] = m_gt_op = p_token_1;
		}

		public variant_type_parameter_list () { }

		// Copy constructor

		public variant_type_parameter_list (variant_type_parameter_list p_variant_type_parameter_list) : base (p_variant_type_parameter_list.id, p_variant_type_parameter_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variant_type_parameter_list.appInfo;
			switch ((production_kind) p_variant_type_parameter_list.kind)
			{
				case production_kind.g_variant_type_parameter_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lt_op = (p_variant_type_parameter_list.m_lt_op != null) ? new SyntaxTreeToken (p_variant_type_parameter_list.m_lt_op) : null) != null) m_lt_op.parent = this;
					if ((children [1] = m_variant_type_parameters = (p_variant_type_parameter_list.m_variant_type_parameters != null) ? new variant_type_parameters (p_variant_type_parameter_list.m_variant_type_parameters) : null) != null) m_variant_type_parameters.parent = this;
					if ((children [2] = m_gt_op = (p_variant_type_parameter_list.m_gt_op != null) ? new SyntaxTreeToken (p_variant_type_parameter_list.m_gt_op) : null) != null) m_gt_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variant_type_parameter_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variant_type_parameter_list (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lt_op?.Dispose ();
			m_variant_type_parameters?.Dispose ();
			m_gt_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variant-type-parameter-list

		// Content changing function(s) associated with production(s) of syntax rule variant-type-parameter-list

		//
		// Content changing function associated with following production(s)
		// variant-type-parameter-list -> '<' variant-type-parameters '>'

		//

		public void change(SyntaxTreeToken p_token, variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameter_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lt_op = p_token;
			children [1] = m_variant_type_parameters = p_variant_type_parameters;
			children [2] = m_gt_op = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variant-type-parameter-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lt_op != null) && m_lt_op.checkInclusion (element) ||
				(m_variant_type_parameters != null) && m_variant_type_parameters.checkInclusion (element) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variant-type-parameter-list

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variant_type_parameter_list_1:
					// emit syntax tree node associated with production
					// variant-type-parameter-list: '<' variant-type-parameters '>'

					s += m_lt_op.Emit (depth - 1);
					s += " ";
					s += m_variant_type_parameters.Emit (depth - 1);
					s += " ";
					s += m_gt_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter-list
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variant_type_parameter_list (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variant_type_parameter_list_1:
					// emit syntax tree node associated with production
					// variant-type-parameter-list: '<' variant-type-parameters '>'

					s += "lt_op";
					s += ' ';
					s += m_variant_type_parameters.EmitProductionTree (depth - 1);
					s += ' ';
					s += "gt_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variant-type-parameter-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variant_type_parameter_list.production_kind kind = (variant_type_parameter_list.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variant_type_parameter_list.production_kind.g_variant_type_parameter_list_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list: '<' variant-type-parameters '>'

						m_lt_op.Visit (visitor, appData);
						m_variant_type_parameters.Visit (visitor, appData);
						m_gt_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lt_op?.reparent (this);
			m_variant_type_parameters?.reparent (this);
			m_gt_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variant-type-parameter-list
		//

		public void _init ()
		{
			m_lt_op = null;
			m_variant_type_parameters = null;
			m_gt_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variant-type-parameter-list

		// counter of all nodes associated with syntax rule variant-type-parameter-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variant-type-parameter-list
		[DataMember (Name = "m_lt_op")] public SyntaxTreeToken m_lt_op { get; private set; }
		[DataMember (Name = "m_variant_type_parameters")] public variant_type_parameters m_variant_type_parameters { get; private set; }
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variant-type-parameter-list

		// delegate function (callback) prototype associated with syntax rule variant-type-parameter-list
		public delegate bool variant_type_parameter_list_Callback (SyntaxTreeCallbackReason reason, variant_type_parameter_list.production_kind kind, variant_type_parameter_list p_variant_type_parameter_list);

		// event associated with syntax rule variant-type-parameter-list
		public event variant_type_parameter_list_Callback variant_type_parameter_list_Event;

		// event trigger associated with syntax rule variant-type-parameter-list
		public bool Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason reason, variant_type_parameter_list.production_kind kind, variant_type_parameter_list p_variant_type_parameter_list)
		{
			bool? status = variant_type_parameter_list_Event?.Invoke (reason, kind, p_variant_type_parameter_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variant-type-parameter-list
		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list
		//

		public void Traverse (variant_type_parameter_list p_variant_type_parameter_list)
		{
			if (p_variant_type_parameter_list.isLocked())
				return;
			p_variant_type_parameter_list.dolock();
			variant_type_parameter_list.production_kind kind = (variant_type_parameter_list.production_kind) p_variant_type_parameter_list.kind;
			p_variant_type_parameter_list.turn_reset ();
			if (Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variant_type_parameter_list))
			switch (kind)
			{
				case variant_type_parameter_list.production_kind.g_variant_type_parameter_list_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list: '<' variant-type-parameters '>'

					if (Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter_list))
						Traverse (p_variant_type_parameter_list.m_variant_type_parameters);
					p_variant_type_parameter_list.turn_inc ();
					Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter_list);
				break;
			}
			Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variant_type_parameter_list);
			p_variant_type_parameter_list.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter-list
		//

		public void TraverseCommon (variant_type_parameter_list p_variant_type_parameter_list)
		{
			variant_type_parameter_list.production_kind kind = (variant_type_parameter_list.production_kind) p_variant_type_parameter_list.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variant_type_parameter_list))
			switch (kind)
			{
				case variant_type_parameter_list.production_kind.g_variant_type_parameter_list_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter-list: '<' variant-type-parameters '>'

						TraverseCommon (p_variant_type_parameter_list.m_lt_op);
						TraverseCommon (p_variant_type_parameter_list.m_variant_type_parameters);
						TraverseCommon (p_variant_type_parameter_list.m_gt_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variant_type_parameter_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variant-type-parameter-list

		//
		// create syntax tree node associated with production
		// variant-type-parameter-list: '<' variant-type-parameters '>'

		//

		public variant_type_parameter_list variant_type_parameter_list_1 (SyntaxTreeToken p_token, variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token_1)
		{
			variant_type_parameter_list p_variant_type_parameter_list_ref = new variant_type_parameter_list(p_token, p_variant_type_parameters, p_token_1);
			p_token.parent = p_variant_type_parameter_list_ref;
			p_variant_type_parameters.parent = p_variant_type_parameter_list_ref;
			p_token_1.parent = p_variant_type_parameter_list_ref;
			Raise_variant_type_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameter_list.production_kind.g_variant_type_parameter_list_1, p_variant_type_parameter_list_ref);
			return p_variant_type_parameter_list_ref;
		}
		#endregion
	};
}
