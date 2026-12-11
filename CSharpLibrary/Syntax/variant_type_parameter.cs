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
	// class associated with syntax rule variant-type-parameter
	//

	[DataContract]
	public class	variant_type_parameter : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variant-type-parameter
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variant-type-parameter
		{
			g_variant_type_parameter_1 = 1,	// attributes-optional variance-annotation-optional type-parameter

		};
		#endregion
		#region production markers associated with the syntax rule variant-type-parameter

		// markers associated with production: variant-type-parameter -> attributes-optional variance-annotation-optional type-parameter

		public enum production_marker_1 : ushort
		{
			m_attributes_optional,
			m_variance_annotation_optional,
			m_type_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variant-type-parameter

		// Constructor declaration(s) associated with production(s) of syntax rule variant-type-parameter

		//
		// Constructor associated with the following production(s)
		// variant-type-parameter -> attributes-optional variance-annotation-optional type-parameter

		//

		public variant_type_parameter (attributes_optional p_attributes_optional, variance_annotation_optional p_variance_annotation_optional, type_parameter p_type_parameter) : base ((uint) ProductionID._variant_type_parameter_ID, (uint) production_kind.g_variant_type_parameter_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_attributes_optional = p_attributes_optional;
			children[1] = m_variance_annotation_optional = p_variance_annotation_optional;
			children[2] = m_type_parameter = p_type_parameter;
		}

		public variant_type_parameter () { }

		// Copy constructor

		public variant_type_parameter (variant_type_parameter p_variant_type_parameter) : base (p_variant_type_parameter.id, p_variant_type_parameter.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variant_type_parameter.appInfo;
			switch ((production_kind) p_variant_type_parameter.kind)
			{
				case production_kind.g_variant_type_parameter_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_attributes_optional = (p_variant_type_parameter.m_attributes_optional != null) ? new attributes_optional (p_variant_type_parameter.m_attributes_optional) : null) != null) m_attributes_optional.parent = this;
					if ((children [1] = m_variance_annotation_optional = (p_variant_type_parameter.m_variance_annotation_optional != null) ? new variance_annotation_optional (p_variant_type_parameter.m_variance_annotation_optional) : null) != null) m_variance_annotation_optional.parent = this;
					if ((children [2] = m_type_parameter = (p_variant_type_parameter.m_type_parameter != null) ? new type_parameter (p_variant_type_parameter.m_type_parameter) : null) != null) m_type_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variant_type_parameter" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variant_type_parameter (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_attributes_optional?.Dispose ();
			m_variance_annotation_optional?.Dispose ();
			m_type_parameter?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variant-type-parameter

		// Content changing function(s) associated with production(s) of syntax rule variant-type-parameter

		//
		// Content changing function associated with following production(s)
		// variant-type-parameter -> attributes-optional variance-annotation-optional type-parameter

		//

		public void change(attributes_optional p_attributes_optional, variance_annotation_optional p_variance_annotation_optional, type_parameter p_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameter_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_attributes_optional = p_attributes_optional;
			children [1] = m_variance_annotation_optional = p_variance_annotation_optional;
			children [2] = m_type_parameter = p_type_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variant-type-parameter
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_attributes_optional != null) && m_attributes_optional.checkInclusion (element) ||
				(m_variance_annotation_optional != null) && m_variance_annotation_optional.checkInclusion (element) ||
				(m_type_parameter != null) && m_type_parameter.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variant-type-parameter

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_variant_type_parameter_1:
					// emit syntax tree node associated with production
					// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

					s += m_attributes_optional.Emit (depth - 1);
					s += " ";
					s += m_variance_annotation_optional.Emit (depth - 1);
					s += " ";
					s += m_type_parameter.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameter
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "variant_type_parameter (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_variant_type_parameter_1:
					// emit syntax tree node associated with production
					// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

					s += m_attributes_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_variance_annotation_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_parameter.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variant-type-parameter

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			variant_type_parameter.production_kind kind = (variant_type_parameter.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case variant_type_parameter.production_kind.g_variant_type_parameter_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

						m_attributes_optional.Visit (visitor, appData);
						m_variance_annotation_optional.Visit (visitor, appData);
						m_type_parameter.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_attributes_optional?.reparent (this);
			m_variance_annotation_optional?.reparent (this);
			m_type_parameter?.reparent (this);
		}

		//
		// initialize object associated with syntax rule variant-type-parameter
		//

		public void _init ()
		{
			m_attributes_optional = null;
			m_variance_annotation_optional = null;
			m_type_parameter = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variant-type-parameter

		// counter of all nodes associated with syntax rule variant-type-parameter
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variant-type-parameter
		[DataMember (Name = "m_attributes_optional")] public attributes_optional m_attributes_optional { get; private set; }
		[DataMember (Name = "m_variance_annotation_optional")] public variance_annotation_optional m_variance_annotation_optional { get; private set; }
		[DataMember (Name = "m_type_parameter")] public type_parameter m_type_parameter { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variant-type-parameter

		// delegate function (callback) prototype associated with syntax rule variant-type-parameter
		public delegate bool variant_type_parameter_Callback (SyntaxTreeCallbackReason reason, variant_type_parameter.production_kind kind, variant_type_parameter p_variant_type_parameter);

		// event associated with syntax rule variant-type-parameter
		public event variant_type_parameter_Callback variant_type_parameter_Event;

		// event trigger associated with syntax rule variant-type-parameter
		public bool Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason reason, variant_type_parameter.production_kind kind, variant_type_parameter p_variant_type_parameter)
		{
			bool? status = variant_type_parameter_Event?.Invoke (reason, kind, p_variant_type_parameter);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variant-type-parameter
		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter
		//

		public void Traverse (variant_type_parameter p_variant_type_parameter)
		{
			if (p_variant_type_parameter.isLocked())
				return;
			p_variant_type_parameter.dolock();
			variant_type_parameter.production_kind kind = (variant_type_parameter.production_kind) p_variant_type_parameter.kind;
			p_variant_type_parameter.turn_reset ();
			if (Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_variant_type_parameter))
			switch (kind)
			{
				case variant_type_parameter.production_kind.g_variant_type_parameter_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

					if (Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter))
						Traverse (p_variant_type_parameter.m_attributes_optional);
					p_variant_type_parameter.turn_inc ();
					if (Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter))
						Traverse (p_variant_type_parameter.m_variance_annotation_optional);
					p_variant_type_parameter.turn_inc ();
					if (Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter))
						Traverse (p_variant_type_parameter.m_type_parameter);
					p_variant_type_parameter.turn_inc ();
					Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_variant_type_parameter);
				break;
			}
			Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_variant_type_parameter);
			p_variant_type_parameter.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameter
		//

		public void TraverseCommon (variant_type_parameter p_variant_type_parameter)
		{
			variant_type_parameter.production_kind kind = (variant_type_parameter.production_kind) p_variant_type_parameter.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_variant_type_parameter))
			switch (kind)
			{
				case variant_type_parameter.production_kind.g_variant_type_parameter_1:
					// traverse syntax tree node associated with production
					// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

						TraverseCommon (p_variant_type_parameter.m_attributes_optional);
						TraverseCommon (p_variant_type_parameter.m_variance_annotation_optional);
						TraverseCommon (p_variant_type_parameter.m_type_parameter);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_variant_type_parameter);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variant-type-parameter

		//
		// create syntax tree node associated with production
		// variant-type-parameter: attributes-optional variance-annotation-optional type-parameter

		//

		public variant_type_parameter variant_type_parameter_1 (attributes_optional p_attributes_optional, variance_annotation_optional p_variance_annotation_optional, type_parameter p_type_parameter)
		{
			variant_type_parameter p_variant_type_parameter_ref = new variant_type_parameter(p_attributes_optional, p_variance_annotation_optional, p_type_parameter);
			p_attributes_optional.parent = p_variant_type_parameter_ref;
			p_variance_annotation_optional.parent = p_variant_type_parameter_ref;
			p_type_parameter.parent = p_variant_type_parameter_ref;
			Raise_variant_type_parameter_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameter.production_kind.g_variant_type_parameter_1, p_variant_type_parameter_ref);
			return p_variant_type_parameter_ref;
		}
		#endregion
	};
}
