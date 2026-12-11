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
	// class associated with syntax rule variant-type-parameters
	//

	[DataContract]
	public class	variant_type_parameters : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule variant-type-parameters
		public enum production_kind : ushort	// enumerated production(s) of syntax rule variant-type-parameters
		{
			g_variant_type_parameters_1 = 1,	// variant-type-parameter

			g_variant_type_parameters_2 = 2,	// variant-type-parameters ',' variant-type-parameter Left

		};
		#endregion
		#region production markers associated with the syntax rule variant-type-parameters

		// markers associated with production: variant-type-parameters -> variant-type-parameter

		public enum production_marker_1 : ushort
		{
			m_variant_type_parameter,
			final
		};

		// markers associated with production: variant-type-parameters -> variant-type-parameters ',' variant-type-parameter Left

		public enum production_marker_2 : ushort
		{
			m_variant_type_parameters,
			m_variant_type_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule variant-type-parameters

		// Constructor declaration(s) associated with production(s) of syntax rule variant-type-parameters

		//
		// Constructor associated with the following production(s)
		// variant-type-parameters -> variant-type-parameter

		//

		public variant_type_parameters (variant_type_parameter p_variant_type_parameter) : base ((uint) ProductionID._variant_type_parameters_ID, (uint) production_kind.g_variant_type_parameters_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_variant_type_parameter = p_variant_type_parameter;
		}

		//
		// Constructor associated with the following production(s)
		// variant-type-parameters -> variant-type-parameters ',' variant-type-parameter Left

		//

		public variant_type_parameters (variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token, variant_type_parameter p_variant_type_parameter) : base ((uint) ProductionID._variant_type_parameters_ID, (uint) production_kind.g_variant_type_parameters_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_variant_type_parameters = p_variant_type_parameters;
			children[1] = m_comma = p_token;
			children[2] = m_variant_type_parameter = p_variant_type_parameter;
		}

		public variant_type_parameters () { }

		// Copy constructor

		public variant_type_parameters (variant_type_parameters p_variant_type_parameters) : base (p_variant_type_parameters.id, p_variant_type_parameters.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_variant_type_parameters.appInfo;
			switch ((production_kind) p_variant_type_parameters.kind)
			{
				case production_kind.g_variant_type_parameters_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_variant_type_parameter = (p_variant_type_parameters.m_variant_type_parameter != null) ? new variant_type_parameter (p_variant_type_parameters.m_variant_type_parameter) : null) != null) m_variant_type_parameter.parent = this;
					break;
				case production_kind.g_variant_type_parameters_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_variant_type_parameters = (p_variant_type_parameters.m_variant_type_parameters != null) ? new variant_type_parameters (p_variant_type_parameters.m_variant_type_parameters) : null) != null) m_variant_type_parameters.parent = this;
					if ((children [1] = m_comma = (p_variant_type_parameters.m_comma != null) ? new SyntaxTreeToken (p_variant_type_parameters.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_variant_type_parameter = (p_variant_type_parameters.m_variant_type_parameter != null) ? new variant_type_parameter (p_variant_type_parameters.m_variant_type_parameter) : null) != null) m_variant_type_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "variant_type_parameters" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new variant_type_parameters (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_variant_type_parameter?.Dispose ();
				node.m_comma?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule variant-type-parameters

		// Content changing function(s) associated with production(s) of syntax rule variant-type-parameters

		//
		// Content changing function associated with following production(s)
		// variant-type-parameters -> variant-type-parameter

		//

		public void change(variant_type_parameter p_variant_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameters_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_variant_type_parameter = p_variant_type_parameter;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// variant-type-parameters -> variant-type-parameters ',' variant-type-parameter Left

		//

		public void change(variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token, variant_type_parameter p_variant_type_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_variant_type_parameters_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_variant_type_parameters = p_variant_type_parameters;
			children [1] = m_comma = p_token;
			children [2] = m_variant_type_parameter = p_variant_type_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule variant-type-parameters
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_variant_type_parameter != null) && node.m_variant_type_parameter.checkInclusion (element) ||
					(node.m_comma != null) && node.m_comma.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule variant-type-parameters

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameters
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variant_type_parameters_1:
						// emit syntax tree node associated with production
						// variant-type-parameters: variant-type-parameter

						s += " " + node.m_variant_type_parameter.Emit (depth - 1);
						break;
					case production_kind.g_variant_type_parameters_2:
						// emit syntax tree node associated with production
						// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

						s += " " + node.m_comma.Emit (depth - 1);
						s += " " + node.m_variant_type_parameter.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule variant-type-parameters
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "variant_type_parameters (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_variant_type_parameters_1:
						// emit syntax tree node associated with production
						// variant-type-parameters: variant-type-parameter

						str += node.m_variant_type_parameter.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_variant_type_parameters_2:
						// emit syntax tree node associated with production
						// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

						str += ' ';
						str += "comma";
						str += ' ';
						str += node.m_variant_type_parameter.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule variant-type-parameters

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameters with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					variant_type_parameters.production_kind kind = (variant_type_parameters.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case variant_type_parameters.production_kind.g_variant_type_parameters_1:
							// traverse syntax tree node associated with production
							// variant-type-parameters: variant-type-parameter

							node.m_variant_type_parameter.Visit (visitor, appData);
							break;
						case variant_type_parameters.production_kind.g_variant_type_parameters_2:
							// traverse syntax tree node associated with production
							// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

							node.m_comma.Visit (visitor, appData);
							node.m_variant_type_parameter.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (variant_type_parameters node = this; node != null; node = node.m_variant_type_parameters)
			{
				node.parent = parent;
				node.m_variant_type_parameter?.reparent (parent);
				node.m_comma?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule variant-type-parameters
		//

		public void _init ()
		{
			m_variant_type_parameter = null;
			m_variant_type_parameters = null;
			m_comma = null;
		}

		public delegate object IteratorDelegate (variant_type_parameters p_variant_type_parameters, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<variant_type_parameters> stack = new Stack<variant_type_parameters> ();
			variant_type_parameters p_variant_type_parameters;
			for (p_variant_type_parameters = this; p_variant_type_parameters != null; p_variant_type_parameters = p_variant_type_parameters.m_variant_type_parameters)
				stack.Push (p_variant_type_parameters);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule variant-type-parameters

		// counter of all nodes associated with syntax rule variant-type-parameters
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule variant-type-parameters
		[DataMember (Name = "m_variant_type_parameter")] public variant_type_parameter m_variant_type_parameter { get; private set; }
		[DataMember (Name = "m_variant_type_parameters")] public variant_type_parameters m_variant_type_parameters { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule variant-type-parameters

		// delegate function (callback) prototype associated with syntax rule variant-type-parameters
		public delegate bool variant_type_parameters_Callback (SyntaxTreeCallbackReason reason, variant_type_parameters.production_kind kind, variant_type_parameters p_variant_type_parameters);

		// event associated with syntax rule variant-type-parameters
		public event variant_type_parameters_Callback variant_type_parameters_Event;

		// event trigger associated with syntax rule variant-type-parameters
		public bool Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason reason, variant_type_parameters.production_kind kind, variant_type_parameters p_variant_type_parameters)
		{
			bool? status = variant_type_parameters_Event?.Invoke (reason, kind, p_variant_type_parameters);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule variant-type-parameters
		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameters
		//

		public void Traverse (variant_type_parameters p_variant_type_parameters)
		{
			if (p_variant_type_parameters.isLocked())
				return;
			if (Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (variant_type_parameters.production_kind) p_variant_type_parameters.kind, p_variant_type_parameters))
				p_variant_type_parameters.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					variant_type_parameters.production_kind kind = (variant_type_parameters.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case variant_type_parameters.production_kind.g_variant_type_parameters_1:
								// traverse syntax tree node associated with production
								// variant-type-parameters: variant-type-parameter

								if (Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variant_type_parameter);
								node.turn_inc ();
								Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case variant_type_parameters.production_kind.g_variant_type_parameters_2:
								// traverse syntax tree node associated with production
								// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

								if (Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_variant_type_parameter);
								node.turn_inc ();
								Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (variant_type_parameters.production_kind) p_variant_type_parameters.kind, p_variant_type_parameters);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule variant-type-parameters
		//

		public void TraverseCommon (variant_type_parameters p_variant_type_parameters)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_variant_type_parameters.kind, p_variant_type_parameters))
				p_variant_type_parameters.Iterate (null, (node, appData) =>
				{
					variant_type_parameters.production_kind kind = (variant_type_parameters.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case variant_type_parameters.production_kind.g_variant_type_parameters_1:
							// traverse syntax tree node associated with production
							// variant-type-parameters: variant-type-parameter

							TraverseCommon (node.m_variant_type_parameter);
							break;
						case variant_type_parameters.production_kind.g_variant_type_parameters_2:
							// traverse syntax tree node associated with production
							// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

							TraverseCommon (node.m_comma);
							TraverseCommon (node.m_variant_type_parameter);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_variant_type_parameters.kind, p_variant_type_parameters);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule variant-type-parameters

		//
		// create syntax tree node associated with production
		// variant-type-parameters: variant-type-parameter

		//

		public variant_type_parameters variant_type_parameters_1 (variant_type_parameter p_variant_type_parameter)
		{
			variant_type_parameters p_variant_type_parameters_ref = new variant_type_parameters(p_variant_type_parameter);
			p_variant_type_parameter.parent = p_variant_type_parameters_ref;
			Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameters.production_kind.g_variant_type_parameters_1, p_variant_type_parameters_ref);
			return p_variant_type_parameters_ref;
		}

		//
		// create syntax tree node associated with production
		// variant-type-parameters: variant-type-parameters ',' variant-type-parameter Left

		//

		public variant_type_parameters variant_type_parameters_2 (variant_type_parameters p_variant_type_parameters, SyntaxTreeToken p_token, variant_type_parameter p_variant_type_parameter)
		{
			variant_type_parameters p_variant_type_parameters_ref = new variant_type_parameters(p_variant_type_parameters, p_token, p_variant_type_parameter);
			p_variant_type_parameters.parent = p_variant_type_parameters_ref;
			p_token.parent = p_variant_type_parameters_ref;
			p_variant_type_parameter.parent = p_variant_type_parameters_ref;
			Raise_variant_type_parameters_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, variant_type_parameters.production_kind.g_variant_type_parameters_2, p_variant_type_parameters_ref);
			return p_variant_type_parameters_ref;
		}
		#endregion
	};
}
