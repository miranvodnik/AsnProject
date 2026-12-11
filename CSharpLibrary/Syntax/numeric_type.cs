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
	// class associated with syntax rule numeric-type
	//

	[DataContract]
	public class	numeric_type : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule numeric-type
		public enum production_kind : ushort	// enumerated production(s) of syntax rule numeric-type
		{
			g_numeric_type_1 = 1,	// integral-type

			g_numeric_type_2 = 2,	// floating-point-type

			g_numeric_type_3 = 3,	// decimal

		};
		#endregion
		#region production markers associated with the syntax rule numeric-type

		// markers associated with production: numeric-type -> integral-type

		public enum production_marker_1 : ushort
		{
			m_integral_type,
			final
		};

		// markers associated with production: numeric-type -> floating-point-type

		public enum production_marker_2 : ushort
		{
			m_floating_point_type,
			final
		};

		// markers associated with production: numeric-type -> decimal

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule numeric-type

		// Constructor declaration(s) associated with production(s) of syntax rule numeric-type

		//
		// Constructor associated with the following production(s)
		// numeric-type -> integral-type

		//

		public numeric_type (integral_type p_integral_type) : base ((uint) ProductionID._numeric_type_ID, (uint) production_kind.g_numeric_type_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_integral_type = p_integral_type;
		}

		//
		// Constructor associated with the following production(s)
		// numeric-type -> floating-point-type

		//

		public numeric_type (floating_point_type p_floating_point_type) : base ((uint) ProductionID._numeric_type_ID, (uint) production_kind.g_numeric_type_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_floating_point_type = p_floating_point_type;
		}

		//
		// Constructor associated with the following production(s)
		// numeric-type -> decimal

		//

		public numeric_type (SyntaxTreeToken p_token) : base ((uint) ProductionID._numeric_type_ID, (uint) production_kind.g_numeric_type_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_decimal = p_token;
		}

		public numeric_type () { }

		// Copy constructor

		public numeric_type (numeric_type p_numeric_type) : base (p_numeric_type.id, p_numeric_type.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_numeric_type.appInfo;
			switch ((production_kind) p_numeric_type.kind)
			{
				case production_kind.g_numeric_type_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_integral_type = (p_numeric_type.m_integral_type != null) ? new integral_type (p_numeric_type.m_integral_type) : null) != null) m_integral_type.parent = this;
					break;
				case production_kind.g_numeric_type_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_floating_point_type = (p_numeric_type.m_floating_point_type != null) ? new floating_point_type (p_numeric_type.m_floating_point_type) : null) != null) m_floating_point_type.parent = this;
					break;
				case production_kind.g_numeric_type_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_decimal = (p_numeric_type.m_decimal != null) ? new SyntaxTreeToken (p_numeric_type.m_decimal) : null) != null) m_decimal.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "numeric_type" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new numeric_type (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_integral_type?.Dispose ();
			m_floating_point_type?.Dispose ();
			m_decimal?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule numeric-type

		// Content changing function(s) associated with production(s) of syntax rule numeric-type

		//
		// Content changing function associated with following production(s)
		// numeric-type -> integral-type

		//

		public void change(integral_type p_integral_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_numeric_type_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_integral_type = p_integral_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// numeric-type -> floating-point-type

		//

		public void change(floating_point_type p_floating_point_type)
		{
			_init ();
			this.kind = (uint) production_kind.g_numeric_type_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_floating_point_type = p_floating_point_type;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// numeric-type -> decimal

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_numeric_type_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_decimal = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule numeric-type
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_integral_type != null) && m_integral_type.checkInclusion (element) ||
				(m_floating_point_type != null) && m_floating_point_type.checkInclusion (element) ||
				(m_decimal != null) && m_decimal.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule numeric-type

		//
		// emit production tree node associated with any production of syntax rule numeric-type
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_numeric_type_1:
					// emit syntax tree node associated with production
					// numeric-type: integral-type

					s += m_integral_type.Emit (depth - 1);
				break;
				case production_kind.g_numeric_type_2:
					// emit syntax tree node associated with production
					// numeric-type: floating-point-type

					s += m_floating_point_type.Emit (depth - 1);
				break;
				case production_kind.g_numeric_type_3:
					// emit syntax tree node associated with production
					// numeric-type: decimal

					s += m_decimal.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule numeric-type
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "numeric_type (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_numeric_type_1:
					// emit syntax tree node associated with production
					// numeric-type: integral-type

					s += m_integral_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_numeric_type_2:
					// emit syntax tree node associated with production
					// numeric-type: floating-point-type

					s += m_floating_point_type.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_numeric_type_3:
					// emit syntax tree node associated with production
					// numeric-type: decimal

					s += "decimal";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule numeric-type

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule numeric-type with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			numeric_type.production_kind kind = (numeric_type.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case numeric_type.production_kind.g_numeric_type_1:
					// traverse syntax tree node associated with production
					// numeric-type: integral-type

						m_integral_type.Visit (visitor, appData);
				break;
				case numeric_type.production_kind.g_numeric_type_2:
					// traverse syntax tree node associated with production
					// numeric-type: floating-point-type

						m_floating_point_type.Visit (visitor, appData);
				break;
				case numeric_type.production_kind.g_numeric_type_3:
					// traverse syntax tree node associated with production
					// numeric-type: decimal

						m_decimal.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_integral_type?.reparent (this);
			m_floating_point_type?.reparent (this);
			m_decimal?.reparent (this);
		}

		//
		// initialize object associated with syntax rule numeric-type
		//

		public void _init ()
		{
			m_integral_type = null;
			m_floating_point_type = null;
			m_decimal = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule numeric-type

		// counter of all nodes associated with syntax rule numeric-type
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule numeric-type
		[DataMember (Name = "m_integral_type")] public integral_type m_integral_type { get; private set; }
		[DataMember (Name = "m_floating_point_type")] public floating_point_type m_floating_point_type { get; private set; }
		[DataMember (Name = "m_decimal")] public SyntaxTreeToken m_decimal { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule numeric-type

		// delegate function (callback) prototype associated with syntax rule numeric-type
		public delegate bool numeric_type_Callback (SyntaxTreeCallbackReason reason, numeric_type.production_kind kind, numeric_type p_numeric_type);

		// event associated with syntax rule numeric-type
		public event numeric_type_Callback numeric_type_Event;

		// event trigger associated with syntax rule numeric-type
		public bool Raise_numeric_type_Event (SyntaxTreeCallbackReason reason, numeric_type.production_kind kind, numeric_type p_numeric_type)
		{
			bool? status = numeric_type_Event?.Invoke (reason, kind, p_numeric_type);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule numeric-type
		//
		// traverse syntax tree node associated with any production of syntax rule numeric-type
		//

		public void Traverse (numeric_type p_numeric_type)
		{
			if (p_numeric_type.isLocked())
				return;
			p_numeric_type.dolock();
			numeric_type.production_kind kind = (numeric_type.production_kind) p_numeric_type.kind;
			p_numeric_type.turn_reset ();
			if (Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_numeric_type))
			switch (kind)
			{
				case numeric_type.production_kind.g_numeric_type_1:
					// traverse syntax tree node associated with production
					// numeric-type: integral-type

					if (Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_numeric_type))
						Traverse (p_numeric_type.m_integral_type);
					p_numeric_type.turn_inc ();
					Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_numeric_type);
				break;
				case numeric_type.production_kind.g_numeric_type_2:
					// traverse syntax tree node associated with production
					// numeric-type: floating-point-type

					if (Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_numeric_type))
						Traverse (p_numeric_type.m_floating_point_type);
					p_numeric_type.turn_inc ();
					Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_numeric_type);
				break;
				case numeric_type.production_kind.g_numeric_type_3:
					// traverse syntax tree node associated with production
					// numeric-type: decimal

				break;
			}
			Raise_numeric_type_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_numeric_type);
			p_numeric_type.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule numeric-type
		//

		public void TraverseCommon (numeric_type p_numeric_type)
		{
			numeric_type.production_kind kind = (numeric_type.production_kind) p_numeric_type.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_numeric_type))
			switch (kind)
			{
				case numeric_type.production_kind.g_numeric_type_1:
					// traverse syntax tree node associated with production
					// numeric-type: integral-type

						TraverseCommon (p_numeric_type.m_integral_type);
				break;
				case numeric_type.production_kind.g_numeric_type_2:
					// traverse syntax tree node associated with production
					// numeric-type: floating-point-type

						TraverseCommon (p_numeric_type.m_floating_point_type);
				break;
				case numeric_type.production_kind.g_numeric_type_3:
					// traverse syntax tree node associated with production
					// numeric-type: decimal

						TraverseCommon (p_numeric_type.m_decimal);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_numeric_type);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule numeric-type

		//
		// create syntax tree node associated with production
		// numeric-type: integral-type

		//

		public numeric_type numeric_type_1 (integral_type p_integral_type)
		{
			numeric_type p_numeric_type_ref = new numeric_type(p_integral_type);
			p_integral_type.parent = p_numeric_type_ref;
			Raise_numeric_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, numeric_type.production_kind.g_numeric_type_1, p_numeric_type_ref);
			return p_numeric_type_ref;
		}

		//
		// create syntax tree node associated with production
		// numeric-type: floating-point-type

		//

		public numeric_type numeric_type_2 (floating_point_type p_floating_point_type)
		{
			numeric_type p_numeric_type_ref = new numeric_type(p_floating_point_type);
			p_floating_point_type.parent = p_numeric_type_ref;
			Raise_numeric_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, numeric_type.production_kind.g_numeric_type_2, p_numeric_type_ref);
			return p_numeric_type_ref;
		}

		//
		// create syntax tree node associated with production
		// numeric-type: decimal

		//

		public numeric_type numeric_type_3 (SyntaxTreeToken p_token)
		{
			numeric_type p_numeric_type_ref = new numeric_type(p_token);
			p_token.parent = p_numeric_type_ref;
			Raise_numeric_type_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, numeric_type.production_kind.g_numeric_type_3, p_numeric_type_ref);
			return p_numeric_type_ref;
		}
		#endregion
	};
}
